using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views.InGame;

public class MechaSyncFor : UiPanelBase
{
	private enum EChildType
	{
		SelfItem,
		TextTitle,
		TextDescription,
		PnlState,
		TexLevelIcon,
		PnlLink,
		TexIconMale,
		TexIconFemale
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncFor _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncFor mechaSyncFor = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val2;
				if (num != 0)
				{
					CustomPromise<bool> val = new CustomPromise<bool>();
					LevelSequencePlayer? levelSequencePlayer = mechaSyncFor.LevelSequencePlayer;
					if (levelSequencePlayer != null)
					{
						UniTaskExtensions.Forget(levelSequencePlayer.PlaySequenceAsync("Close", val));
					}
					val2 = UniTask.WhenAll<bool>(new UniTask<bool>[1] { val.Promise }).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003COnBeforeHideAsync_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int CurrentLevel = -1;

	private HashSet<int> LevelsHasShowTips = new HashSet<int>();

	private int HandleId = -1;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected MechaSyncInGameData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUITexture? texture2 = GetTexture(7);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void SetSyncLevel(int level)
	{
		if (CurrentLevel != level)
		{
			CurrentLevel = level;
			if (LevelsHasShowTips.Contains(CurrentLevel))
			{
				SetActive(visibility: false);
				return;
			}
			ShowLevelTips(level);
			LevelsHasShowTips.Add(CurrentLevel);
			SetActive(visibility: true);
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
		}
	}

	private void ShowLevelTips(int level)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = Data?.LevelConfig;
		if (val.HasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "MechaSync_LevelTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			MechaSyncLevels value = val.Value;
			instance.SetLocalTextNew(text, value.SyncBuffSimpleDesc(level - 1));
			if (MechaSyncDefine.LinkLevelTitleMaterialMap.ContainsKey(level))
			{
				string resourceId = MechaSyncDefine.LinkLevelTitleMaterialMap[level];
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
				LoadMaterial(resourcePath);
			}
			if (MechaSyncDefine.LinkLevelIconMap.ContainsKey(level))
			{
				string resourceId2 = MechaSyncDefine.LinkLevelIconMap[level];
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(resourceId2);
				SetTextureByPath(resourcePath2, GetTexture(4));
			}
			UUITexture? texture = GetTexture(4);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(level < 4);
			}
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(level >= 4);
			}
		}
	}

	private void LoadMaterial(string path)
	{
		CancelLoad();
		HandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(path, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				((UUIBatchGeometryRenderable)text).SetCustomUIMaterial(material);
			}
		}), 102, "Ui.GameplayUi");
	}

	private void CancelLoad()
	{
		if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleId = -1;
		}
	}

	private void Clear()
	{
		LevelsHasShowTips.Clear();
		CancelLoad();
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
	}

	public void SetData(MechaSyncInGameData data)
	{
		Data = data;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__15))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
