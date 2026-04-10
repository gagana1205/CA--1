import socket
import sqlite3
import json

HOST = '127.0.0.1'  # Localhost
PORT = 65432        # Port

# Auto-create database and table
conn = sqlite3.connect('registration.db')
cursor = conn.cursor()
cursor.execute('''
CREATE TABLE IF NOT EXISTS customers (
    reg_no INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL,
    address TEXT NOT NULL,
    pps_number TEXT NOT NULL,
    driving_license TEXT NOT NULL
)
''')
conn.commit()
conn.close()
print("Database ready! Server starting...")

# Start TCP server
server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server_socket.bind((HOST, PORT))
server_socket.listen()
print(f"Server running at {HOST}:{PORT}, waiting for clients...")

while True:
    conn, addr = server_socket.accept()
    print(f"Connected by {addr}")

    data = conn.recv(1024).decode()
    if not data:
        conn.close()
        continue

    customer = json.loads(data)
    name = customer['name']
    address = customer['address']
    pps = customer['pps_number']
    license = customer['driving_license']

    # Save data to database
    db = sqlite3.connect('registration.db')
    cursor = db.cursor()
    cursor.execute('''
        INSERT INTO customers (name, address, pps_number, driving_license)
        VALUES (?, ?, ?, ?)
    ''', (name, address, pps, license))
    db.commit()
    reg_no = cursor.lastrowid
    db.close()

    # Send registration number back to client
    conn.send(str(reg_no).encode())
    conn.close()