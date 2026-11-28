import json
import socket

import numpy as np

import gymnasium as gym
from gymnasium.spaces import MultiDiscrete, Box, Dict

class RWEnvironment():
    def __init__(self, tiles_radius=3):
        self.tiles_radius = tiles_radius
        self.message_bytes = (10 + (tiles_radius * 2 + 1) * (tiles_radius * 2 + 1) * 3) * 4

        self.buffer = bytearray(self.message_bytes)
        self.memoryview = memoryview(self.buffer)

        self.bridge = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.bridge.bind(("127.0.0.1", 7474))
        self.bridge.listen(1)

        self.conn = None
        self.connect()

    def connect(self):
        print("Waiting for connection...")
        self.conn, _ = self.bridge.accept()
        print("Connection established")

        self.reset([0, 0], [0, 0])
        self.get_obs()

    def actions_to_bytes(self, actions):
        header_buffer = bytearray()
        buffer = bytearray()

        buffer.extend(actions.get("horizontalMovement", 1).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("verticalMovement", 1).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("jump", 0).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("pickup", 0).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("thrw", 0).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("reset", 0).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("shouldTeleport", 0).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("restartSession", 0).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("customTarget", 0).to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("startPos", [0, 0])[0].to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("startPos", [0, 0])[1].to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("targetPos", [0, 0])[0].to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("targetPos", [0, 0])[1].to_bytes(4, byteorder="little"))
        buffer.extend(actions.get("tilesRadius", 0).to_bytes(4, byteorder="little"))

        header_buffer.extend(len(buffer).to_bytes(4, byteorder="little"))

        return header_buffer, buffer

    def get_obs(self):
        if not self.conn:
            raise Exception("Client is not connected, make sure to call connect() before using environment")

        bytes_left = self.message_bytes
        while bytes_left > 0:
           nbytes = self.conn.recv_into(self.memoryview, bytes_left)
           bytes_left -= nbytes

        data = np.frombuffer(self.buffer, dtype=np.float32)

        observation = {
            "relativePos": [data[0], data[1]],
            "velocity": [data[2], data[3]],
            "airInLungs": data[4],
            "consious": data[5],
            "dead": data[6],
            "food": data[7],
            "targetPos": [data[8], data[9]],
            "tiles": data[10:].reshape(self.tiles_radius * 2 + 1, self.tiles_radius * 2 + 1, 3),
        }

        return observation

    def perform_actions(self, actions):
        header_buffer, buffer = self.actions_to_bytes(actions)
        self.conn.sendall(header_buffer + buffer)

    def reset(self, start_pos, target_pos, should_teleport=False, restart_session=False, custom_target=False):
        actions = {
            "horizontalMovement": 0,
            "verticalMovement": 0,
            "jump": False,
            "pickup": False,
            "thrw": False,
            "reset": True,
            "shouldTeleport": should_teleport,
            "restartSession": restart_session,
            "customTarget": custom_target,
            "startPos": start_pos,
            "targetPos": target_pos,
            "tilesRadius": self.tiles_radius,
        }
        self.perform_actions(actions)


class GymnasiumWrapper(gym.Env):
    def __init__(self, tiles_radius=3):
        super().__init__()

        self.tiles_radius = tiles_radius

        self.rw_env = RWEnvironment(tiles_radius)

        self.observation_space = Dict({
            "relativePos": Box(low=0, high=np.inf, shape=(2,)),
            "targetPos": Box(low=0, high=np.inf, shape=(2,)),
            "velocity": Box(low=-np.inf, high=np.inf, shape=(2,)),
            "tiles": Box(low=-1, high=1, shape=(3, tiles_radius * 2 + 1, tiles_radius * 2 + 1)),
            "airInLungs": Box(low=0, high=1, shape=(1,)),
            "consious": Box(low=0, high=1, shape=(1,)),
            "dead": Box(low=0, high=1, shape=(1,)),
            "food": Box(low=0, high=1, shape=(1,)),
        })

        self.action_space = MultiDiscrete([3, 3, 2, 2, 2])

    def get_obs(self):
        observation = self.rw_env.get_obs()

        observation = {
            "relativePos": np.array(observation["relativePos"], dtype=np.float32),
            "targetPos": np.array(observation["targetPos"], dtype=np.float32),
            "velocity": np.array(observation["velocity"], dtype=np.float32),
            "tiles": np.array(observation["tiles"], dtype=np.float32).transpose(2, 0, 1),
            "airInLungs": np.array([observation["airInLungs"]], dtype=np.float32),
            "consious": np.array([observation["consious"]], dtype=np.float32),
            "dead": np.array([observation["dead"]], dtype=np.float32),
            "food": np.array([observation["food"]], dtype=np.float32),
        }

        return observation

    def perform_actions(self, action):
        action = np.asarray(action).flatten()

        action = {
            "step": 0,
            "horizontalMovement": int(action[0]),
            "verticalMovement": int(action[1]),
            "jump": bool(action[2]),
            "pickup": bool(action[3]),
            "thrw": bool(action[4]),
            "reset": False,
            "shouldTeleport": False,
            "customTarget": False,
        }

        self.rw_env.perform_actions(action)

    def step(self, action):
        self.perform_actions(action)

        observation = self.get_obs()

        reward = 0

        return observation, reward, False, False, {}

    def reset(self, seed=None, options=None):
        super().reset(seed=seed)

        self.rw_env.reset([0, 0], [0, 0])

        return self.get_obs(), {}
