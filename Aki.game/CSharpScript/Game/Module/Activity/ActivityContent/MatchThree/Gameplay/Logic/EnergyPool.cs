namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class EnergyPool
{
	public int Energy { get; private set; }

	public void Charge(int amount)
	{
		Energy += amount;
	}

	public bool Reached(int node)
	{
		return Energy >= node;
	}

	public void Reset()
	{
		Energy = 0;
	}

	public void StartNewCycle(int fullNode)
	{
		Energy -= fullNode;
		if (Energy < 0)
		{
			Energy = 0;
		}
	}
}
