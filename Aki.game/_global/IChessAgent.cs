using System;

public interface IChessAgent
{
	void Move(Vector location, Rotator rotator, bool performIsForward, Action finishCallback);

	void Teleport(Vector location, Rotator rotator);

	void Perform(int type, Vector? pointLocation, Action finishCallback);

	Vector? GetLocation();
}
