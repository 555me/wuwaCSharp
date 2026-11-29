namespace UnrealEngine;

public interface ITransform
{
	IVector GetLocation();

	void SetLocation(IVector value);

	IQuat GetRotation();

	void SetRotation(IQuat value);

	IVector GetScale3D();

	void SetScale3D(IVector value);
}
