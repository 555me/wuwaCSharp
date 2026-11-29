using System.Collections.Generic;

public class FoleySynthAllConfig
{
	public List<FoleySynthModel1Config> FoleySynthModel1Configs = new List<FoleySynthModel1Config>();

	public List<FoleySynthModel2Config> FoleySynthModel2Configs = new List<FoleySynthModel2Config>();

	public int Model2AccelerationMaxCount;

	public int Model2VelocityMaxCount;

	public int CurLoadCount;

	public bool IsLoadSuccess()
	{
		return CurLoadCount == 0;
	}
}
