using SFML.Graphics;
using SFML.System;
using SFML.Window;

class PlayerController
{
    private RigidbodyObject _player;
    private Camera _camera;

    private float _sensivity;
    private float _moveSpeed;
    private float _jumpForce;

    public PlayerController(Camera camera, RigidbodyObject player, float moveSpeed, float sensivity, float jumpForce)
    {
        _camera = camera;
        _player = player;

        _moveSpeed = moveSpeed;
        _sensivity = sensivity;
        _jumpForce = jumpForce;
    }

    private void Move(Vector2f input)
    {
        Vector3f forward = new Vector3f(
            MathF.Sin(_camera.Yaw),
            0f,
            MathF.Cos(_camera.Yaw)
        ) * input.Y;

        Vector3f right = new Vector3f(
            MathF.Sin(_camera.Yaw + MathF.PI / 2),
            0f,
            MathF.Cos(_camera.Yaw + MathF.PI / 2)
        ) * input.X;
        
        _player.Move((forward + right ).Normalized() * _moveSpeed);
    }
    private void Rotate(Vector2i input)
    {
        _camera.Yaw += input.X * _sensivity;
        _camera.Pitch += input.Y * _sensivity;

        _camera.Pitch = MathF.Max(MathF.Min(_camera.Pitch, MathF.PI / 2), MathF.PI / -2);
    }
    private void TryJump()
    {
        Console.WriteLine(_player.IsGrounded);
        if(_player.IsGrounded)
            _player.AddYForce(_jumpForce);
    }

    public void ReadInput(RenderWindow window)
    {
        Vector2f moveInput = new Vector2f(0, 0);

        Vector2i mouseDelta = Mouse.GetPosition(window);

        Mouse.SetPosition(new Vector2i(0, 0), window);

        if(Keyboard.IsKeyPressed(Keyboard.Key.W)) moveInput.Y = 1;
        else if(Keyboard.IsKeyPressed(Keyboard.Key.S)) moveInput.Y = -1;

        if(Keyboard.IsKeyPressed(Keyboard.Key.D)) moveInput.X = 1;
        else if(Keyboard.IsKeyPressed(Keyboard.Key.A)) moveInput.X = -1;

        if(Keyboard.IsKeyPressed(Keyboard.Key.Space)) TryJump();

        if(moveInput != new Vector2f(0, 0))
            Move(moveInput);
            
        Rotate(mouseDelta);
    }

}