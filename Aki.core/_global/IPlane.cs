using UnrealEngine;

public interface IPlane : IVector, IVector2D
{
	double W { get; set; }

	double[] Tuple { get; set; }

	IPlane MultiplyEqual(double inB);

	IPlane MultiplyEqual(IPlane inB);

	IPlane MultiplyEqual(Vector inB, Vector outV);

	Vector Multiply(Vector inB, Vector outV);

	Vector Multiply(double inB, Vector outV);
}
