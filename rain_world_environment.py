import json
import socket

class RWEnvironment():
    def __init__(self):
        self.bridge = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.bridge.bind(("127.0.0.1", 7474))
        self.bridge.listen(1)

    def connect(self):
        print("Waiting for connection...")
        self.conn, _ = self.bridge.accept()
        print("Connection established")

    def get_obs(self):
        try:
            _ = self.conn
        except:
            raise Exception("Client is not connected")
        
        data = ""

        while "\n" not in data:
            chunk = self.conn.recv(1024).decode("UTF-8-Sig")
            if chunk == "":
                return ""
            data += chunk

        data = json.loads(data)
        data["tiles"] = json.loads(data["tiles"])
        return data
    
    def perform_actions(self, actions):
        self.conn.send(f"{json.dumps(actions)}\n".encode("UTF-8"))
