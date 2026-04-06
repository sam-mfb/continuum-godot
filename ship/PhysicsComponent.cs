using Godot;
using System;

public partial class PhysicsComponent : Node
{
	// These appear in the Godot Inspector UI
	[Export] public float Drag = 0.98f;
	[Export] public float Acceleration = 500.0f;
	
	public Vector2 Velocity = Vector2.Zero;
	
	public Vector2 CalculateNewPosition(Vector2 currentPos, Vector2 thrustVector, double delta)
	{
		// 1. Apply thrust
		Velocity += thrustVector * (float)delta;
		
		// 2. Apply your custom "feel" (Drag)
		Velocity *= Drag;
		
		// 3. Return the new position
		return currentPos + (Velocity * (float)delta);
	}
}
