import json
import socket

import numpy as np

class RWEnvironment():
    def __init__(self):
        self.message_bytes = (8 + 7 * 7 * 3) * 4

        self.buffer = bytearray(self.message_bytes)
        self.memoryview = memoryview(self.buffer)

        self.bridge = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.bridge.bind(("127.0.0.1", 7474))
        self.bridge.listen(1)

    def connect(self):
        print("Waiting for connection...")
        self.conn, _ = self.bridge.accept()
        print("Connection established")

        self.reset([0, 0])
        self.get_obs()

    def get_obs(self):
        try:
            _ = self.conn
        except:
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
            "tiles": data[8:].reshape(7, 7, 3),
        }

        return observation

    def perform_actions(self, actions):
        self.conn.send(f"{json.dumps(actions)}\n".encode("UTF-8"))

    def reset(self, start_pos):
        actions = {
            "horizontalMovement": 0,
            "verticalMovement": 0,
            "jump": False,
            "pickup": False,
            "thrw": False,
            "reset": True,
            "startPos": start_pos,
        }
        self.perform_actions(actions)
