using System;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class RegisterPhotoCameraComponentAttribute : Attribute
{
	public EPhotoCameraComponent Id { get; }

	public RegisterPhotoCameraComponentAttribute(EPhotoCameraComponent id)
	{
		Id = id;
	}
}
