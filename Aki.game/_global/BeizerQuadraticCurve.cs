public class BeizerQuadraticCurve
{
	protected Vector? PointA;

	protected Vector? PointB;

	protected Vector? ControlPoint;

	protected Vector TempVector = Vector.Create();

	protected Vector TempVector2 = Vector.Create();

	protected Vector TempVector3 = Vector.Create();

	public void InitByThreePoints(Vector pointA, Vector pointB, Vector controlPoint)
	{
		PointA = pointA;
		PointB = pointB;
		ControlPoint = controlPoint;
	}

	public void InitByPhysics(Vector pointA, Vector pointB, Vector speedA, double delta)
	{
		PointA = pointA;
		PointB = pointB;
		speedA.Multiply(delta, TempVector);
		ControlPoint = Vector.Create();
		PointA.Addition(TempVector, ControlPoint);
	}

	public void InitByFactor(Vector pointA, Vector pointB, Vector upVetcor, double factor, double centerFactor)
	{
		PointA = pointA;
		PointB = pointB;
		ControlPoint = Vector.Create();
		PointB.Subtraction(PointA, TempVector);
		double num = TempVector.Size();
		TempVector.CrossProduct(upVetcor, TempVector2);
		TempVector2.Normalize(9.99999993922529E-09);
		PointA.Addition(PointB, TempVector3);
		TempVector3.Multiply(centerFactor, TempVector3);
		TempVector2.Multiply(num * factor, TempVector2);
		TempVector2.Addition(TempVector3, ControlPoint);
	}

	public Vector GetPos(double factor)
	{
		double num = 1.0 - factor;
		PointA.Multiply(num * num, TempVector);
		ControlPoint.Multiply(2.0 * num * factor, TempVector2);
		TempVector.Addition(TempVector2, TempVector3);
		PointB.Multiply(factor * factor, TempVector2);
		TempVector3.Addition(TempVector2, TempVector);
		return TempVector;
	}

	public Vector GetDerivativeAt(double factor)
	{
		double num = 1.0 - factor;
		PointA.Multiply(-2.0 * num, TempVector);
		ControlPoint.Multiply(2.0 * num - 2.0 * factor, TempVector2);
		TempVector.Addition(TempVector2, TempVector3);
		PointB.Multiply(2.0 * factor, TempVector2);
		TempVector3.Addition(TempVector2, TempVector);
		return TempVector;
	}

	public double GetPolylineLength()
	{
		ControlPoint.Subtraction(PointA, TempVector);
		PointB.Subtraction(PointA, TempVector2);
		return TempVector.Size() + TempVector2.Size();
	}
}
