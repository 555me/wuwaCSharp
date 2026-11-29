using System.Collections.Generic;

public interface ICameraControllerBase
{
	void OnStart();

	void OnEnd();

	void Update(float deltaTime);

	string Name();

	IEnumerable<(string, object)> MemberIter();
}
