"""Configura la clave demo en privado; no modifica SQL ni cambia claves ya inicializadas."""
import getpass
import json
from pathlib import Path
import subprocess
import sys

if not sys.stdin.isatty():
    sys.exit('Ejecutar en una terminal interactiva.')
password = getpass.getpass('Clave demo local (10–128 caracteres, letra y número): ')
if not 10 <= len(password) <= 128 or not any(c.isalpha() for c in password) or not any(c.isdigit() for c in password):
    sys.exit('Clave inválida. No se guardó nada.')
if password != getpass.getpass('Confirmar clave demo: '):
    sys.exit('La confirmación no coincide. No se guardó nada.')
result = subprocess.run(['dotnet', 'user-secrets', 'set', '--project', str(Path(__file__).resolve().parents[1])],
    input=json.dumps({'Demo:Password': password}), text=True, capture_output=True)
if result.returncode:
    sys.exit('No se pudo guardar la clave; revisar SDK/proyecto localmente.')
print('Demo:Password guardada en User Secrets. SQL no se ha modificado.')
print('El inicializador solo completa hashes nulos: cambiar este secreto no restablece cuentas existentes.')
