using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGridFog : UiPanelBase
{
	protected LevelSequencePlayer? LevelSequencePlayer;

	private bool HasVision;

	protected override void OnRegisterComponent()
	{
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetVision(bool bHasVision, bool bAnim)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (HasVision == bHasVision)
		{
			return;
		}
		HasVision = bHasVision;
		if (bHasVision)
		{
			string[] array = new string[3] { "Disappear", "Disappear1", "Disappear2" };
			int num = (int)Math.Floor(new Random().NextDouble() * (double)array.Length);
			CustomPromise<bool> stopPromise = new CustomPromise<bool>();
			UniTaskExtensions.ContinueWith(LevelSequencePlayer.PlaySequenceAsync(array[num], stopPromise), (Action)(() =>
			{
				SetActive(visibility: false);
			}));
		}
		else
		{
			SetActive(visibility: true);
		}
	}
}
