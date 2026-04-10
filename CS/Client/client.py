import socket
import json

HOST = '127.0.0.1'  # Must match server
PORT = 65432

# Collect customer info
name = input("Enter your name: ")
address = input("Enter your address: ")
pps_number = input("Enter your PPS number: ")
driving_license = input("Enter your Driving License: ")

customer = {
    "name": name,
    "address": address,
    "pps_number": pps_number,
    "driving_license": driving_license
}

# Connect to server and send data
client_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client_socket.connect((HOST, PORT))
client_socket.send(json.dumps(customer).encode())

# Receive registration number
reg_no = client_socket.recv(1024).decode()
print(f"Your unique registration number is: {reg_no}")

client_socket.close()