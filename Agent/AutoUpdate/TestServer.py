import secrets
import socket
import os
from time import sleep
from time import *          
import time
from OpenSSL import crypto
from string import ascii_letters
from string import digits
import rsa
from Crypto.PublicKey import RSA
from Crypto.Cipher import PKCS1_v1_5
from Crypto.Random import get_random_bytes
from cryptography.fernet import Fernet
import base64

client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client_socket.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
client_socket.bind(('localhost', 8999))
client_socket.listen(1)


newestVersion = "V1.1"
fileName = 'cmd.exe'

current_dir = os.path.dirname(__file__)
newestFile = os.path.join(current_dir, "Versions", newestVersion, fileName)

def CheckIfMessageIsValid(msg):
    return msg.startswith("|Little->") and msg.endswith("<-Brother|")

def ConvertToReadableMessage(msg):
    return msg[9:len(msg)-10]

def ConvertToClientReadableMessage(msg):
    if isinstance(msg, str):
        return "|Little->" + msg + "<-Brother|"
    else:
        return b"|Little->" + msg + b"<-Brother|"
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

        if not CheckIfMessageIsValid(msg):
            print("Invalid message format.")
            conn.send(b"Invalid message format.")
            break
        if ConvertToReadableMessage(msg) == "Public:":
            data = conn.recv(2048)
            msg = data.decode()
            if not CheckIfMessageIsValid(msg):
                print("Invalid message format.")
                conn.send(b"Invalid message format.")
                break
            clientPublicKey = ConvertToReadableMessage(msg)
            print("Client Public Key: ", clientPublicKey)
            k = RSA.import_key(clientPublicKey.encode('ascii'))
            Kcipher = PKCS1_v1_5.new(k)
            symmetricKey = Fernet.generate_key()
            Sk = Fernet(symmetricKey)
            encrypted = Kcipher.encrypt(symmetricKey)
            Test = Sk.encrypt(b"TEST MESSAGE")
            print("Test Encrypted Message:", Test)
            print("Test Decrypted Message:", Sk.decrypt(Test))

            print("Generated Symmetric Key:", symmetricKey)
            print("Encrypted Symmetric Key:", base64.b64encode(encrypted))
            conn.send(ConvertToClientReadableMessage(base64.b64encode(encrypted).decode()).encode('utf-8'))
            data = conn.recv(512)
            msg = data.decode()
            if not CheckIfMessageIsValid(msg):
                print("Invalid message format.")
                conn.send(b"Invalid message format.")
                break
            if Sk.decrypt(ConvertToReadableMessage(str(msg)).encode()) == b'GOT_SYMMETRIC_KEY':
                print("Got OK!")
                conn.send(bytes(ConvertToClientReadableMessage(Sk.encrypt(b"VERIFIED_CLIENT_SERVER_SYMMETRIC_KEY")).decode('ascii'), 'ascii'))
                data = conn.recv(512)
                msg = data.decode()
                if not CheckIfMessageIsValid(msg):
                    print("Invalid message format.")
                    conn.send(b"Invalid message format.")
                    break
                msg = ConvertToReadableMessage(msg)
                msg = Sk.decrypt(msg.encode()).decode('utf-8')
                version = msg.split("My Version is ")[1]
                print(version)
                if version == newestVersion:
                    conn.send(bytes(ConvertToClientReadableMessage(Sk.encrypt(b"none")), 'utf-8'))
                    isFinished = True
                    break
                else:
                    conn.send(bytes(ConvertToClientReadableMessage(Sk.encrypt(b"update").decode('ascii')), 'ascii'))
                    #conn.send(bytes(Sk.encrypt(str(os.path.getsize(newestFile)) + "<|>" + fileName.encode()), 'utf-8'))
                    #sleep(1)
            else:
                break
            isFinished = True
            break
            #continue


        # msg = ConvertToReadableMessage(msg)
        # version = msg.split("My Version is ")[1]
        # print(version)
        # if version == newestVersion:
        #     conn.send(bytes(ConvertToClientReadableMessage("none"), 'utf-8'))
        #     isFinished = True
        #     break
        # else:
        #     conn.send(bytes(ConvertToClientReadableMessage("update"), 'utf-8'))
        #     conn.send(bytes(str(os.path.getsize(newestFile)) + "<|>" + fileName, 'utf-8'))
        #     sleep(1)
        # with conn, open(newestFile, "rb") as f:
        #     print("Sending file:", newestFile)
        #     while chunk := f.read(8192):
        #         print(chunk.hex())
        #         conn.sendall(chunk)
        #     try:
        #         print("File sent successfully.")
        #         conn.shutdown(socket.SHUT_WR)
        #     except OSError:
        #         pass
        #with open(newestFile, "rb") as f:
        #    while True:
        #        data = f.read(512)
        #        if not data:
        #            break
        #        print(data.hex())
        #        conn.send(data)
            isFinished = True
            break
# import socket, os

# HOST, PORT = "127.0.0.1", 8999
# fileName = "cmd.exe"
# current_dir = os.path.dirname(__file__)
# file_path = os.path.join(current_dir, "Versions", "V1.1", fileName)

# server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
# server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
# server.bind((HOST, PORT))
# server.listen(1)
# print(f"Listening on {HOST}:{PORT}")

# conn, addr = server.accept()
# print("Connection from:", addr)
# with conn, open(file_path, "rb") as f:
#     while chunk := f.read(8192):
#         conn.sendall(chunk)
#     # Signal EOF so the C# CopyToAsync finishes
#     try:
#         conn.shutdown(socket.SHUT_WR)
#     except OSError:
#         pass

# server.close()
# print("Done.")