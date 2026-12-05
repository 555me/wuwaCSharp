using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public abstract class GridPopupViewModelBase
{
	protected GridPopupView View;

	public bool IsEnd;

	public MapGridData GridData;

	public MapRogueGameInfo GameInfo;

	public abstract bool HasBtnDetail { get; }

	public GridPopupViewModelBase(MapGridData gridData, MapRogueGameInfo gameInfo)
	{
		GridData = gridData;
		GameInfo = gameInfo;
	}

	public void BindView(GridPopupView view)
	{
		View = view;
	}

	public bool EventAvailable()
	{
		bool flag = GameInfo.MoveState == EMovePathType.CanMove;
		bool flag2 = GridData.IsUnlock();
		return flag & flag2;
	}

	public virtual UniTask Init()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual string? GetSubTxtInfo()
	{
		return null;
	}

	public virtual void GetBtnDetailFunc()
	{
	}

	public void OnClickedClose()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnd)
		{
			IsEnd = true;
			GameInfo.GameStage = EMapRogueGameStage.Norm;
			View?.CloseMeAsync();
		}
	}

	public virtual void RefreshTop()
	{
	}

	public virtual void RefreshBottom()
	{
	}

	public virtual void RefreshFunctional()
	{
	}

	public void MoveButtonFunction(int _)
	{
		if (!IsEnd)
		{
			IsEnd = true;
			GameInfo.RequestMove(confirmCloseSelf);
		}
		void confirmCloseSelf(bool confirm)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			IsEnd = confirm;
			if (confirm)
			{
				View.CloseMeAsync();
			}
		}
	}

	public virtual UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return null;
	}
}
