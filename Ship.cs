using Godot;

public partial class Ship : Node2D
{
	private PhysicsComponent _physics;

	public override void _Ready()
	{
		// Link to the child node we created in the GUI
		_physics = GetNode<PhysicsComponent>("PhysicsComponent");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 thrust = Vector2.Zero;

		// Rotation logic
		if (Input.IsActionPressed("ui_left")) Rotation -= 3.0f * (float)delta;
		if (Input.IsActionPressed("ui_right")) Rotation += 3.0f * (float)delta;

		// Thrust logic (Vector2.Up is -Y in Godot, so we rotate it)
		if (Input.IsActionPressed("ui_up"))
		{
			thrust = Vector2.Up.Rotated(Rotation) * _physics.Acceleration;
		}

		// Apply the math from our component
		Position = _physics.CalculateNewPosition(Position, thrust, delta);
		
		ScreenWrap();
	}

	private void ScreenWrap()
	{
		Vector2 screenSize = GetViewportRect().Size;
		Position = new Vector2(
			Mathf.PosMod(Position.X, screenSize.X),
			Mathf.PosMod(Position.Y, screenSize.Y)
		);
	}
}
