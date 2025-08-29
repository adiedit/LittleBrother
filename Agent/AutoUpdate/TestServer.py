import socket
import os
from time import sleep
from time import *          
import time

client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client_socket.bind(('localhost', 8999))
client_socket.listen(1)


newestVersion = "V1.1"
fileName = 'Test.txt'

current_dir = os.path.dirname(__file__)
newestFile = os.path.join(current_dir, "Versions", newestVersion, fileName)

isFinished = False
while not isFinished:
    conn, addr = client_socket.accept()
    print("Connection from:", addr)

    while True:
        data = conn.recv(512)
        if not data:
            break
        msg = data.decode()
        print("Received:", msg)
        version = msg.split("My Version is ")[1]
        print(version)
        if version == newestVersion:
            conn.send(b"none")
            isFinished = True
            break
        else:
            conn.send(b"update")
            conn.send(bytes(str(os.path.getsize(newestFile)) + "<|>" + fileName, 'utf-8'))
            sleep(1)
            with open(newestFile, "rb") as f:
                while True:
                    data = f.read(512)
                    if not data:
                        break
                    conn.send(data)
            isFinished = True
            break