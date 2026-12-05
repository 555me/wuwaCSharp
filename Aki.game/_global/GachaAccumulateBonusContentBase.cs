using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public abstract class GachaAccumulateBonusContentBase : UiPanelBase
{
	public abstract void RefreshView(int accumulateId);

	public abstract UniTask PlayStartSequence();

	public abstract UniTask PlayCloseSequence();

	public abstract void SetOnClickBackButtonCallBack(Action callback);
}
