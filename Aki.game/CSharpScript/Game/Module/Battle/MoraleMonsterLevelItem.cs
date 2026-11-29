using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class MoraleMonsterLevelItem : StateExtraItemBase
{
	private enum EChildType
	{
		LevelText,
		LevelDiffTexture,
		LightTexture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLevelDiffSprite_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public MoraleMonsterLevelItem _003C_003E4__this;

		public EMoraleLevelDiffType index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					string path = this.path;
					MoraleMonsterLevelItem moraleMonsterLevelItem = _003C_003E4__this;
					EMoraleLevelDiffType index = this.index;
					CustomPromise tcs = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? sprite, string _) =>
					{
						if (sprite == null)
						{
							Log.Instance.Error((ELogModule)35, (ELogAuthor)68, "怪物士气等级差图标加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
						}
						else
						{
							if (moraleMonsterLevelItem.LevelDiffTextureMap == null)
							{
								moraleMonsterLevelItem.LevelDiffTextureMap = new Dictionary<EMoraleLevelDiffType, UTexture>();
							}
							moraleMonsterLevelItem.LevelDiffTextureMap[index] = sprite;
						}
						tcs.SetResult();
					}), 100, "js_undefined");
					UniTask promise = tcs.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLevelDiffSprite_003Ed__21>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleMonsterLevelItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleMonsterLevelItem moraleMonsterLevelItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = moraleMonsterLevelItem.LoadLevelDiffSprite("/Game/Aki/UI/UIResources/UiFight/Image/Flag/T_EmenyMoraleLevelGray.T_EmenyMoraleLevelGray", EMoraleLevelDiffType.Easy);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_007d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00e1:
					val.GetResult();
					val2 = moraleMonsterLevelItem.LoadLevelDiffSprite("/Game/Aki/UI/UIResources/UiFight/Image/Flag/T_EmenyMoraleLevelRed.T_EmenyMoraleLevelRed", EMoraleLevelDiffType.Hard);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_007d:
					val.GetResult();
					val2 = moraleMonsterLevelItem.LoadLevelDiffSprite("/Game/Aki/UI/UIResources/UiFight/Image/Flag/T_EmenyMoraleLevelYellow.T_EmenyMoraleLevelYellow", EMoraleLevelDiffType.Normal);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				val.GetResult();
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

	private const string LEVEL_DIFF_SPRITE_EASY = "/Game/Aki/UI/UIResources/UiFight/Image/Flag/T_EmenyMoraleLevelGray.T_EmenyMoraleLevelGray";

	private const string LEVEL_DIFF_SPRITE_NORMAL = "/Game/Aki/UI/UIResources/UiFight/Image/Flag/T_EmenyMoraleLevelYellow.T_EmenyMoraleLevelYellow";

	private const string LEVEL_DIFF_SPRITE_HARD = "/Game/Aki/UI/UIResources/UiFight/Image/Flag/T_EmenyMoraleLevelRed.T_EmenyMoraleLevelRed";

	private const string LEVEL_DIFF_COLOR_EASY = "#000000cc";

	private const string LEVEL_DIFF_COLOR_NORMAL = "#ff9517cc";

	private const string LEVEL_DIFF_COLOR_HARD = "#ff1e18cc";

	private Dictionary<EMoraleLevelDiffType, UTexture>? LevelDiffTextureMap;

	private UUITexture? LevelDiffTexture;

	private UUITexture? LightTexture;

	private int MoraleLevel = 1;

	private EMoraleLevelDiffType? MoraleLevelDiffType;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__14))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		LevelDiffTexture = GetTexture(1);
		LightTexture = GetTexture(2);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		EventSystem.Instance.Add(EEventName.OnMoraleSumLevelChanged, (Delegate)new Action<int, int, int, int>(OnMoraleSumLevelChanged));
	}

	protected override void OnBeforeDestroy()
	{
		LevelDiffTextureMap?.Clear();
		LevelSequencePlayer?.Clear();
		EventSystem.Instance.Remove(EEventName.OnMoraleSumLevelChanged, (Delegate)new Action<int, int, int, int>(OnMoraleSumLevelChanged));
		base.OnBeforeDestroy();
	}

	private void OnMoraleSumLevelChanged(int oldLevel, int newLevel, int oldTempLevel, int newTempLevel)
	{
		SetMoraleLevelDiff(MoraleLevel);
	}

	protected override void OnInitExtraParams(ExtraItemParams param)
	{
		int moraleLevel = ((MoraleLevelItemParams)param).MoraleLevel;
		SetMoraleLevel(moraleLevel);
	}

	private void SetMoraleLevel(int moraleLevel)
	{
		MoraleLevel = moraleLevel;
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(moraleLevel.ToString());
		}
		SetMoraleLevelDiff(moraleLevel);
	}

	private void SetMoraleLevelDiff(int moraleLevel)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		EMoraleLevelDiffType moraleLevelDiffType = MoraleBattleModel.Instance.GetMoraleLevelDiffType(moraleLevel);
		if (moraleLevelDiffType == MoraleLevelDiffType)
		{
			return;
		}
		MoraleLevelDiffType = moraleLevelDiffType;
		if (LevelDiffTextureMap != null && LevelDiffTextureMap.TryGetValue(moraleLevelDiffType, out UTexture value))
		{
			UUITexture? levelDiffTexture = LevelDiffTexture;
			if (levelDiffTexture != null)
			{
				((UUITextureBase)levelDiffTexture).SetTexture(value);
			}
		}
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		switch (moraleLevelDiffType)
		{
		case EMoraleLevelDiffType.Easy:
		{
			UUITexture? lightTexture3 = LightTexture;
			if (lightTexture3 != null)
			{
				((UUIItem)lightTexture3).SetColor(FColor.FromHex("#000000cc"));
			}
			LevelSequencePlayer?.PlaySequencePurely("Start01");
			break;
		}
		case EMoraleLevelDiffType.Normal:
		{
			UUITexture? lightTexture2 = LightTexture;
			if (lightTexture2 != null)
			{
				((UUIItem)lightTexture2).SetColor(FColor.FromHex("#ff9517cc"));
			}
			LevelSequencePlayer?.PlaySequencePurely("Start03");
			break;
		}
		case EMoraleLevelDiffType.Hard:
		{
			UUITexture? lightTexture = LightTexture;
			if (lightTexture != null)
			{
				((UUIItem)lightTexture).SetColor(FColor.FromHex("#ff1e18cc"));
			}
			LevelSequencePlayer?.PlaySequencePurely("Start02");
			break;
		}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadLevelDiffSprite_003Ed__21))]
	private UniTask LoadLevelDiffSprite(string path, EMoraleLevelDiffType index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLevelDiffSprite_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLevelDiffSprite_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
