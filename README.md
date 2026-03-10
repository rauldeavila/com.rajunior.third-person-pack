# Third Person Pack

Pacote Unity (UPM) com combo de movimentacao de personagem em terceira pessoa + camera orbital.

## Incluido

- `Runtime/ThirdPersonInputSource.cs`
- `Runtime/ThirdPersonCharacterMotor.cs`
- `Runtime/ThirdPersonCameraRig.cs`

## Requisitos

- Unity 6 (6000.x)
- Input System (`com.unity.inputsystem`)

## Instalacao (Git)

No `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.rajunior.third-person-pack": "https://github.com/<seu-user>/third-person-pack.git#1.0.0"
  }
}
```

## Setup Rapido

1. No player (ex: `Capsule`), adicione `CharacterController`, `ThirdPersonInputSource` e `ThirdPersonCharacterMotor`.
2. Na camera principal, adicione `ThirdPersonCameraRig` e configure `Target` para o player.
3. Ajuste velocidades, distancia e pitch no inspector.

## Versionamento

- Use tags semanticas no repositorio do pacote (`1.0.0`, `1.1.0`, etc).
- Atualize a versao no `manifest.json` do jogo com `#tag`.
