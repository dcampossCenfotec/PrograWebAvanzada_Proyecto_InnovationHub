"""Genera una clave de token y la guarda por stdin; requiere confirmación al rotarla."""
import base64
from pathlib import Path
import secrets
import subprocess
import json
import sys

if not sys.stdin.isatty():
    sys.exit('Ejecutar en terminal interactiva. No se guardó ninguna clave.')
print('Guardar una clave nueva invalidará las sesiones emitidas con la clave anterior.')
if input('Escribe CONFIGURAR para continuar: ') != 'CONFIGURAR':
    sys.exit('Sin cambios.')
payload={'Token:Key':base64.b64encode(secrets.token_bytes(48)).decode('ascii')}
result=subprocess.run(['dotnet','user-secrets','set','--project',str(Path(__file__).resolve().parents[1])],
    input=json.dumps(payload),text=True,capture_output=True)
if result.returncode:
    sys.exit('No se pudo guardar Token:Key. Revisar SDK/proyecto localmente.')
print('Token:Key guardada en User Secrets; valor no mostrado. Reinicia la API.')
