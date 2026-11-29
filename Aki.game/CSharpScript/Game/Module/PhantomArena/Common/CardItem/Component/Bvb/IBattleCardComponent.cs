using System;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component.Bvb;

public interface IBattleCardComponent
{
	Action<EToggleState> CardClickCallback { get; set; }

	Func<UUIItem, UniTask> PlayHitEffect { get; set; }

	UiSequencePlayer RootUiSequencePlayer { get; set; }

	void SetCardData(PhantomCardData data);

	UniTask InitEffect();

	UniTask InitSpine();

	void Refresh(PhantomCardData data);

	UniTask RefreshAsync(PhantomCardData data);

	UUIExtendToggle GetCardToggle();

	void SetDebugText();

	void PlaySequence(string name);

	void PlaySpineAnim(string animName, bool isLoop);

	void PlayEffect();

	UUIItem GetRootItem();
}
