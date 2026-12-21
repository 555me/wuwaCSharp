using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Container.MapOperation;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class MapExploreToolController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass25_0 _003C_003E4__this;

			private TreasureBoxSlotInfo _003CslotInfo_003E5__2;

			private Awaiter<IMessage> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Expected Obj, but got Unknown
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Expected Obj, but got Unknown
				//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass25_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						_003CslotInfo_003E5__2 = MapModel.Instance.GetBoxSlotInfoByMarkId(obj.markId);
						RemoveTreasureBoxSlotRequest val = new RemoveTreasureBoxSlotRequest();
						val.DetectionSlotId = _003CslotInfo_003E5__2.DetectionSlotId;
						val2 = Net.Instance.CallAsync((ERequestMessageId)29459, (IMessage)(object)val, 0).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					RemoveTreasureBoxSlotResponse val3 = (RemoveTreasureBoxSlotResponse)val2.GetResult();
					if ((int)val3.Code != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.Code, 23318);
					}
					else
					{
						MapModel.Instance.RemoveBoxSlotInfo(_003CslotInfo_003E5__2.DetectionSlotId);
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003CslotInfo_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CslotInfo_003E5__2 = null;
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

		public int markId;

		internal bool _003CRemoveTreasureBoxSlotRequest_003Eb__0()
		{
			if (MapModel.Instance.GetBoxSlotInfoByMarkId(markId) == null)
			{
				return false;
			}
			return true;
		}

		[AsyncStateMachine(typeof(_003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed))]
		internal UniTask _003CRemoveTreasureBoxSlotRequest_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckUseSoundBoxSkillRequestAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IExploreToolResponse> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			IExploreToolResponse result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					CheckUseSoundBoxSkillRequest val = new CheckUseSoundBoxSkillRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)26947, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CCheckUseSoundBoxSkillRequestAsync_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CheckUseSoundBoxSkillResponse val3 = (CheckUseSoundBoxSkillResponse)val2.GetResult();
				result = new ExploreToolResponse
				{
					PhantomSkillId = ERouletteExploreId.声匣探测,
					Content = new OneOf<AddTemporaryTeleportResponse, AddTreasureBoxSlotResponse, CheckUseSoundBoxSkillResponse, UseSoundBoxSkillResponse>(val3)
				};
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CHandleLocalPreRequestUseCheckAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MapExploreToolController _003C_003E4__this;

		public MapExploreToolUsingInfo usingInfo;

		private Awaiter<IExploreToolResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapExploreToolController mapExploreToolController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IExploreToolResponse> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (OnlineModel.Instance.GetIsTeamModel() && !OnlineModel.Instance.GetIsMyTeam())
				{
					mapExploreToolController.PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.NotHost);
					result = true;
				}
				else
				{
					if (usingInfo.PhantomSkillId != 1011)
					{
						goto IL_014e;
					}
					if (!MapExploreToolModel.Instance.IsToolReachPlaceLimit((ERouletteExploreId)usingInfo.PhantomSkillId))
					{
						val = mapExploreToolController.CheckUseSoundBoxSkillRequestAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IExploreToolResponse>, _003CHandleLocalPreRequestUseCheckAsync_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00c7;
					}
					(int, EMarkType)? soundBoxDetectMarkCalc = MapModel.Instance.GetSoundBoxDetectMarkCalc();
					if (!soundBoxDetectMarkCalc.HasValue)
					{
						goto IL_014e;
					}
					usingInfo.MarkId = soundBoxDetectMarkCalc.Value.Item1;
					usingInfo.MarkType = soundBoxDetectMarkCalc.Value.Item2;
					mapExploreToolController.PromptUseTip(usingInfo, EMapExploreToolUseTipId.SoundBoxUseReachLimit);
					mapExploreToolController.OnUseExploreToolSuccess(usingInfo, useAgain: true);
					result = true;
				}
				goto end_IL_000e;
				IL_014e:
				result = false;
				goto end_IL_000e;
				IL_00c7:
				IExploreToolResponse result2 = val.GetResult();
				result = mapExploreToolController.PromptTipByResp(usingInfo, result2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CHandleUseMapExploreToolAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapExploreToolController _003C_003E4__this;

		public MapExploreToolUsingInfo usingInfo;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapExploreToolController mapExploreToolController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = mapExploreToolController.HandleLocalPreRequestUseCheckAsync(usingInfo).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleUseMapExploreToolAsync_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					mapExploreToolController.HandleRequestConfirmBox(usingInfo);
				}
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

	private static MapExploreToolController? _Instance;

	public static MapExploreToolController Instance => _Instance;

	public override bool Init()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
	}

	protected override void OnRemoveEvents()
	{
	}

	public void CheckUseMapExploreTool(int charId, int skillId)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		ERouletteExploreId? phantomSkillIdBySkillId = MapExploreToolModel.Instance.GetPhantomSkillIdBySkillId(skillId);
		if (!phantomSkillIdBySkillId.HasValue)
		{
			return;
		}
		EntityHandle? entityById = CreatureModel.Instance.GetEntityById(charId);
		object obj;
		if (entityById == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityById.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent != null)
		{
			MapExploreToolUsingInfo mapExploreToolUsingInfo = new MapExploreToolUsingInfo();
			mapExploreToolUsingInfo.CharId = charId;
			mapExploreToolUsingInfo.Pos = characterActorComponent.FloorLocation;
			mapExploreToolUsingInfo.Rot = characterActorComponent.ActorRotationProxy;
			mapExploreToolUsingInfo.SkillId = skillId;
			mapExploreToolUsingInfo.PhantomSkillId = (int)phantomSkillIdBySkillId.Value;
			if (!LocalPreCheck(mapExploreToolUsingInfo))
			{
				Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 客户端检测未通过", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)mapExploreToolUsingInfo)));
				OnFinishedUsingMapExploreTool(mapExploreToolUsingInfo, succeed: false);
			}
			else
			{
				MapExploreToolModel.Instance.SetCharExploreSkillBusy(isBusy: true);
				HandleUseMapExploreToolAsync(mapExploreToolUsingInfo);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CHandleUseMapExploreToolAsync_003Ed__4))]
	private UniTask HandleUseMapExploreToolAsync(MapExploreToolUsingInfo usingInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleUseMapExploreToolAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.usingInfo = usingInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleUseMapExploreToolAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void NoCheckUseMapExploreTool(MapExploreToolUsingInfo usingInfo)
	{
		Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 请求正式使用探索工具", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
		RequestUsingDetectionSkill(usingInfo, (IExploreToolResponse response) =>
		{
			if (response != null && MapExploreToolModel.Instance.IsRespMeanSuccess(usingInfo, (ExploreToolResponse)response))
			{
				PromptUseTip(usingInfo, EMapExploreToolUseTipId.MapExploreToolDeploySuccess);
				OnUseExploreToolSuccess(usingInfo);
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("UsingInfo", usingInfo);
				buffer[1] = ("Response", response);
				instance.Error((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 探索工具使用失败", (ReadOnlySpan<(string, object)>)buffer);
				OnFinishedUsingMapExploreTool(usingInfo, succeed: false);
			}
		});
	}

	private void OnFinishedUsingMapExploreTool(MapExploreToolUsingInfo usingInfo, bool succeed)
	{
		MapExploreToolModel.Instance.SetCharExploreSkillBusy(isBusy: false);
		if (!succeed)
		{
			EntityHandle? entityById = CreatureModel.Instance.GetEntityById(usingInfo.CharId);
			object obj;
			if (entityById == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityById.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillCdComponent>() : null);
			}
			((CharacterSkillCdComponent)obj)?.ModifyCdTime(new long[1] { usingInfo.SkillId }, 0f, -1f);
		}
	}

	private bool LocalPreCheck(MapExploreToolUsingInfo usingInfo)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		if (MapExploreToolModel.Instance.GetCharExploreSkillBusy())
		{
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 使用过快，当前仍在请求使用探索工具中", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.WorldMapView) != null)
		{
			return false;
		}
		if (FormationDataController.Instance.GlobalIsInFight)
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.InFight);
			return false;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(usingInfo.CharId);
		object obj;
		if (entityById == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityById.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		object obj2;
		if (entityById == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity2 = entityById.Entity;
			obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterUnifiedStateComponent>() : null);
		}
		CharacterUnifiedStateComponent characterUnifiedStateComponent = (CharacterUnifiedStateComponent)obj2;
		if (entityById == null || characterActorComponent == null || characterUnifiedStateComponent == null)
		{
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 使用者异常", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		if (!characterActorComponent.IsAutonomousProxy)
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.NotHost);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 非主控使用", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		object obj3;
		if (entityById == null)
		{
			obj3 = null;
		}
		else
		{
			WorldEntity? entity3 = entityById.Entity;
			obj3 = ((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterDriveVehicleComponent>() : null);
		}
		CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj3;
		bool flag = characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsOnVehicle && characterDriveVehicleComponent != null && (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5;
		ECharPositionState positionState = characterUnifiedStateComponent.PositionState;
		BaseTagComponent baseTagComponent;
		if (positionState != ECharPositionState.Ground)
		{
			WorldEntity? entity4 = entityById.Entity;
			baseTagComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<BaseTagComponent>() : null);
			if (usingInfo.PhantomSkillId != 1012)
			{
				goto IL_01e1;
			}
			if (positionState != ECharPositionState.Water)
			{
				WorldEntity? entity5 = entityById.Entity;
				if (entity5 == null || ((Entity)entity5).GetComponent<CreatureDataComponent>()?.IsMecha() != true || baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲悬浮"]))
				{
					goto IL_01e1;
				}
			}
		}
		goto IL_023b;
		IL_01e1:
		if (!flag || baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.地面状态"]))
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.NotOnGround);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 非贴地使用", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		goto IL_023b;
		IL_023b:
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstType == 1)
			{
				int? num;
				if (!config.HasValue)
				{
					num = null;
				}
				else
				{
					valueOrDefault = config.GetValueOrDefault();
					num = valueOrDefault.InstSubType;
				}
				int? num2 = num;
				if (num2.Value == 13)
				{
					if (usingInfo.PhantomSkillId == 1010)
					{
						return LocalPreCheckTempTeleporterPlacement(usingInfo);
					}
					return true;
				}
			}
		}
		PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.IllegalExploreToolUsingPos);
		Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 非大世界使用", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
		return false;
	}

	private bool LocalPreCheckTempTeleporterPlacement(MapExploreToolUsingInfo usingInfo)
	{
		if (usingInfo.PhantomSkillId != 1010)
		{
			return false;
		}
		if (!LevelFuncFlagModel.Instance.GetFuncFlagEnable(ELevelFuncFlagId.TempTeleporterPlacement))
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.TempTeleporterPlacementBanned);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 放置临时传送点功能被禁用", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		EntityHandle? entityById = CreatureModel.Instance.GetEntityById(usingInfo.CharId);
		object obj;
		if (entityById == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityById.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		if (obj != null && ((BaseTagComponent)obj).HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.处于区域内部"]))
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.IllegalExploreToolUsingPos);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 处于水下战斗空泡内，禁止放置临时传送点", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		if (!MapModel.Instance.IsInMapPolygon(usingInfo.Pos))
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.IllegalExploreToolUsingPos);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 不在世界开放区域内", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		if (!MapModel.Instance.IsPlayerInStandardGravity)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(EMapExploreToolCheckTipId.AbnormalGravityCannotAddTemporary.ToEnumString());
			return false;
		}
		if (!CheckUpperSpaceEnoughForRole((IVector)(object)usingInfo.Pos))
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.IllegalExploreToolUsingPos);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 目标位置空余高度不足", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		if (!CheckOnEntity((IVector)(object)usingInfo.Pos))
		{
			PromptCheckTip(usingInfo, EMapExploreToolCheckTipId.IllegalExploreToolUsingPos);
			Log.Instance.Info((ELogModule)61, (ELogAuthor)19, "[MapExploreTool] 临时传送点放置在实体上", new ReadOnlySpan<(string, object)>(("UsingInfo", (object)usingInfo)));
			return false;
		}
		return true;
	}

	private bool CheckUpperSpaceEnoughForRole(IVector footPos)
	{
		UTraceCapsuleElement capsuleTrace = TraceElementModel.Instance.GetCapsuleTrace();
		if (capsuleTrace == null)
		{
			return false;
		}
		((UTraceBaseElement)capsuleTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		capsuleTrace.HalfHeight = 85f;
		capsuleTrace.Radius = 25f;
		Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
		commonStartLocation.DeepCopy(footPos);
		commonStartLocation.Z += 85.0;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)capsuleTrace, (IVector)(object)commonStartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)capsuleTrace, (IVector)(object)commonStartLocation);
		bool flag = TraceElementCommon.Instance.CapsuleTrace(capsuleTrace, "CheckUpperSpaceEnoughForRole");
		TraceElementModel.Instance.ClearCapsuleTrace();
		return !flag;
	}

	private bool CheckOnEntity(IVector footPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		UTraceLineElement val = new UTraceLineElement();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val).bIsSingle = true;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		((UTraceBaseElement)val).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
		commonStartLocation.DeepCopy(footPos);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)val, (IVector)(object)commonStartLocation);
		commonStartLocation.Z -= 85.0;
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)val, (IVector)(object)commonStartLocation);
		bool flag = TraceElementCommon.Instance.LineTrace(val, "CheckOnEntity");
		UKuroHitResult hitResult = ((UTraceBaseElement)val).HitResult;
		if (flag && hitResult != null && hitResult.bBlockingHit && hitResult.Actors.Num() > 0)
		{
			AActor val2 = hitResult.Actors.Get(0).Get();
			object obj;
			if (val2 == null)
			{
				obj = null;
			}
			else
			{
				USceneComponent rootComponent = val2.RootComponent;
				obj = ((rootComponent != null) ? ((UActorComponent)rootComponent).GetOwner() : null);
			}
			if (((obj != null) ? new bool?(((AActor)obj).Tags.Contains(CharacterNameDefines.Instance.INVALID_POS)) : ((bool?)null)) == true)
			{
				return false;
			}
		}
		return true;
	}

	private void HandleServerResp(MapExploreToolUsingInfo usingInfo, IExploreToolResponse response)
	{
		if (response != null)
		{
			bool flag = PromptTipByResp(usingInfo, response);
			bool flag2 = HandleServerRespConfirmBox(usingInfo, response);
			if (MapExploreToolModel.Instance.IsRespMeanCheckPass(usingInfo, (ExploreToolResponse)response))
			{
				if (!flag2)
				{
					PromptUseTip(usingInfo, EMapExploreToolUseTipId.MapExploreToolDeploySuccess);
					OnUseExploreToolSuccess(usingInfo);
				}
				return;
			}
			if (usingInfo.PhantomSkillId == 1011 && HandleServerPreCheckSoundBoxDetect(usingInfo, response))
			{
				return;
			}
			if (!flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("UsingInfo", usingInfo);
				buffer[1] = ("Response", response);
				instance.Warn((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 服务端检测结果未提示或处理，可能发生了意料之外的错误", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("UsingInfo", usingInfo);
			buffer2[1] = ("Response", response);
			instance2.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 服务端检测未通过", (ReadOnlySpan<(string, object)>)buffer2);
		}
		OnFinishedUsingMapExploreTool(usingInfo, succeed: false);
	}

	private bool HandleServerPreCheckSoundBoxDetect(MapExploreToolUsingInfo usingInfo, IExploreToolResponse? response)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (usingInfo.PhantomSkillId != 1011)
		{
			return false;
		}
		if (response != null && (int)((ExploreToolResponse)response).GetErrorCode() == 1900010)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("UsingInfo", usingInfo);
			buffer[1] = ("Response", response);
			instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 不请求正式使用探索工具，直接认为执行成功", (ReadOnlySpan<(string, object)>)buffer);
			OnUseExploreToolSuccess(usingInfo, useAgain: true);
			return true;
		}
		return false;
	}

	private void OnUseExploreToolSuccess(MapExploreToolUsingInfo usingInfo, bool useAgain = false)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("UsingInfo", usingInfo);
		buffer[1] = ("useAgain", useAgain);
		instance.Info((ELogModule)61, (ELogAuthor)64, "[MapExploreTool] 探索工具使用成功", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Emit(EEventName.OnUseMapExploreToolSuccess, usingInfo, useAgain);
		OnFinishedUsingMapExploreTool(usingInfo, succeed: true);
	}

	[AsyncStateMachine(typeof(_003CHandleLocalPreRequestUseCheckAsync_003Ed__14))]
	private UniTask<bool> HandleLocalPreRequestUseCheckAsync(MapExploreToolUsingInfo usingInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleLocalPreRequestUseCheckAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.usingInfo = usingInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleLocalPreRequestUseCheckAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool HandleRequestConfirmBox(MapExploreToolUsingInfo usingInfo)
	{
		Action requestFunc = () =>
		{
			TExploreToolResponseCallBack callback = (IExploreToolResponse response) =>
			{
				HandleServerResp(usingInfo, response);
			};
			RequestUsingDetectionSkill(usingInfo, callback);
		};
		EConfirmBoxConfigId? confirmBoxId = MapExploreToolModel.Instance.GetConfirmBoxId(usingInfo);
		if (!confirmBoxId.HasValue)
		{
			if (CheckAndPromptPhantomSkillCostTip(usingInfo))
			{
				return false;
			}
			requestFunc();
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(confirmBoxId.Value);
		switch (confirmBoxId)
		{
		case EConfirmBoxConfigId.UseSoundBoxDetector:
		case EConfirmBoxConfigId.UseTempTeleportPointer:
		case EConfirmBoxConfigId.UseTempTeleportPointerAtLimit:
		{
			string text = null;
			int? num = null;
			int? num2 = null;
			Dictionary<int, int> costByPhantomSkillId = RouletteConfig.Instance.GetCostByPhantomSkillId(usingInfo.PhantomSkillId);
			if (costByPhantomSkillId != null && costByPhantomSkillId.Count == 1)
			{
				foreach (KeyValuePair<int, int> item in costByPhantomSkillId)
				{
					num = item.Key;
					num2 = item.Value;
				}
				text = ItemConfig.Instance.GetItemName(num.Value);
			}
			if (costByPhantomSkillId == null)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)64, $"[MapExploreTool] 查询不到确认框{confirmBoxId}对应的道具", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				confirmBoxDataNew.ItemIdMap = costByPhantomSkillId;
			}
			if (text == null || !num2.HasValue)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)64, $"[MapExploreTool] 查询不到确认框{confirmBoxId}对应的文本参数", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				confirmBoxDataNew.SetTextArgs(text, num2.Value.ToString());
			}
			break;
		}
		}
		Action value = () =>
		{
			if (!CheckAndPromptPhantomSkillCostTip(usingInfo))
			{
				requestFunc();
			}
		};
		Action value2 = () =>
		{
			OnFinishedUsingMapExploreTool(usingInfo, succeed: false);
		};
		confirmBoxDataNew.FunctionMap.Add(1, value2);
		confirmBoxDataNew.FunctionMap.Add(2, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	private bool HandleServerRespConfirmBox(MapExploreToolUsingInfo usingInfo, IExploreToolResponse response)
	{
		EConfirmBoxConfigId? confirmBoxId = MapExploreToolModel.Instance.GetConfirmBoxId(usingInfo, (ExploreToolResponse)response);
		if (!confirmBoxId.HasValue)
		{
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(confirmBoxId.Value);
		Action value = () =>
		{
			if (!CheckAndPromptPhantomSkillCostTip(usingInfo))
			{
				NoCheckUseMapExploreTool(usingInfo);
			}
		};
		Action value2 = () =>
		{
			OnFinishedUsingMapExploreTool(usingInfo, succeed: false);
		};
		confirmBoxDataNew.FunctionMap.Add(1, value2);
		confirmBoxDataNew.FunctionMap.Add(2, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	private bool CheckAndPromptPhantomSkillCostTip(MapExploreToolUsingInfo usingInfo)
	{
		int? num = null;
		int? num2 = null;
		Dictionary<int, int> costByPhantomSkillId = RouletteConfig.Instance.GetCostByPhantomSkillId(usingInfo.PhantomSkillId);
		if (costByPhantomSkillId != null && costByPhantomSkillId.Count == 1)
		{
			foreach (KeyValuePair<int, int> item in costByPhantomSkillId)
			{
				num = item.Key;
				num2 = item.Value;
			}
		}
		if (num.HasValue && num2.HasValue)
		{
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(num.Value);
			if (num2 > commonItemCount)
			{
				EMapExploreToolCheckTipId? notEnoughTipsId = MapExploreToolModel.Instance.GetNotEnoughTipsId(usingInfo);
				if (!notEnoughTipsId.HasValue)
				{
					return false;
				}
				PromptCheckTip(usingInfo, notEnoughTipsId.Value);
				return true;
			}
		}
		return false;
	}

	private bool PromptTipByResp(MapExploreToolUsingInfo usingInfo, IExploreToolResponse response)
	{
		EMapExploreToolCheckTipId? respTipsId = MapExploreToolModel.Instance.GetRespTipsId(usingInfo, (ExploreToolResponse)response);
		if (!respTipsId.HasValue)
		{
			return false;
		}
		PromptCheckTip(usingInfo, respTipsId.Value);
		return true;
	}

	private void PromptCheckTip(MapExploreToolUsingInfo usingInfo, EMapExploreToolCheckTipId promptId)
	{
		List<object> list = new List<object>();
		switch (promptId)
		{
		case EMapExploreToolCheckTipId.ToolActivating:
		{
			string nameByPhantomSkillId = RouletteConfig.Instance.GetNameByPhantomSkillId(usingInfo.PhantomSkillId);
			if (nameByPhantomSkillId == null || nameByPhantomSkillId.Length <= 0)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 查询不到通用提示" + promptId.ToEnumString() + "对应的技能名参数", default(ReadOnlySpan<(string, object)>));
				return;
			}
			list.Add(nameByPhantomSkillId);
			break;
		}
		case EMapExploreToolCheckTipId.TempTeleporterCostNotEnough:
		case EMapExploreToolCheckTipId.SoundBoxDetectorCostNotEnough:
		{
			Dictionary<int, int> costByPhantomSkillId = RouletteConfig.Instance.GetCostByPhantomSkillId(usingInfo.PhantomSkillId);
			if (costByPhantomSkillId == null || costByPhantomSkillId.Count <= 0)
			{
				return;
			}
			int itemId = 0;
			using (Dictionary<int, int>.Enumerator enumerator = costByPhantomSkillId.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					itemId = enumerator.Current.Key;
				}
			}
			string itemName = ItemConfig.Instance.GetItemName(itemId);
			if (itemName == null || itemName.Length <= 0)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 查询不到通用提示" + promptId.ToEnumString() + "对应的道具名参数", default(ReadOnlySpan<(string, object)>));
				return;
			}
			list.Add(itemName);
			break;
		}
		}
		GenericPromptController.Instance.ShowPromptByCode(promptId.ToEnumString(), list.ToArray());
	}

	private void PromptUseTip(MapExploreToolUsingInfo usingInfo, EMapExploreToolUseTipId promptId)
	{
		List<object> list = new List<object>();
		if (promptId == EMapExploreToolUseTipId.MapExploreToolDeploySuccess)
		{
			string nameByPhantomSkillId = RouletteConfig.Instance.GetNameByPhantomSkillId(usingInfo.PhantomSkillId);
			if (nameByPhantomSkillId == null || nameByPhantomSkillId.Length <= 0)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)40, $"[MapExploreTool] 查询不到通用提示{promptId}对应的技能名参数", default(ReadOnlySpan<(string, object)>));
				return;
			}
			list.Add(nameByPhantomSkillId);
		}
		GenericPromptController.Instance.ShowPromptByCode(promptId.ToEnumString(), list.ToArray());
	}

	private void RequestUsingDetectionSkill(MapExploreToolUsingInfo usingInfo, TExploreToolResponseCallBack callback)
	{
		switch ((ERouletteExploreId)usingInfo.PhantomSkillId)
		{
		case ERouletteExploreId.声匣探测:
			Instance.UseSoundBoxSkillRequest(callback);
			break;
		case ERouletteExploreId.物资探测:
			Instance.AddTreasureBoxSlotRequest(callback);
			break;
		case ERouletteExploreId.临时传送:
			Instance.AddTemporaryTeleportRequest(usingInfo, callback);
			break;
		}
	}

	public void CollectiblesDetectionRequest(int id, Action<bool> onResponseCallback)
	{
		CollectiblesDetectionRequest val = CollectiblesDetectionRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)18540, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			CollectiblesDetectionResponse val2 = (CollectiblesDetectionResponse)(object)((msg is CollectiblesDetectionResponse) ? msg : null);
			if (val2 == null)
			{
				onResponseCallback(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)22489);
				onResponseCallback(obj: false);
			}
			else
			{
				onResponseCallback(obj: true);
			}
		}), 0);
	}

	private void UseSoundBoxSkillRequest(TExploreToolResponseCallBack callback)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		UseSoundBoxSkillRequest val = new UseSoundBoxSkillRequest();
		Net.Instance.Call((ERequestMessageId)20421, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			UseSoundBoxSkillResponse val2 = (UseSoundBoxSkillResponse)msg;
			if ((int)val2.Code != 0 && (int)val2.Code != 1900010)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 29857);
			}
			else
			{
				ExploreToolResponse response = new ExploreToolResponse
				{
					PhantomSkillId = ERouletteExploreId.声匣探测,
					Content = new OneOf<AddTemporaryTeleportResponse, AddTreasureBoxSlotResponse, CheckUseSoundBoxSkillResponse, UseSoundBoxSkillResponse>(val2)
				};
				callback(response);
			}
		}), 0);
	}

	private void AddTreasureBoxSlotRequest(TExploreToolResponseCallBack callback)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		AddTreasureBoxSlotRequest val = new AddTreasureBoxSlotRequest();
		Net.Instance.Call((ERequestMessageId)22510, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			AddTreasureBoxSlotResponse val2 = (AddTreasureBoxSlotResponse)msg;
			if ((int)val2.Code != 0 && (int)val2.Code != 1900015)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 19055);
			}
			else
			{
				MapModel.Instance.UpdateBoxSlotInfo(val2.TreasureBoxSlotInfo);
				ExploreToolResponse response = new ExploreToolResponse
				{
					PhantomSkillId = ERouletteExploreId.物资探测,
					Content = new OneOf<AddTemporaryTeleportResponse, AddTreasureBoxSlotResponse, CheckUseSoundBoxSkillResponse, UseSoundBoxSkillResponse>(val2)
				};
				callback(response);
			}
		}), 0);
	}

	public void RemoveTreasureBoxSlotRequest(int markId)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals4.markId = markId;
		Func<bool> isValidate = () => MapModel.Instance.GetBoxSlotInfoByMarkId(CS_0024_003C_003E8__locals4.markId) != null;
		Func<UniTask> execute = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass25_0._003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass25_0._003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass25_0._003C_003CRemoveTreasureBoxSlotRequest_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		MapOperationQueue.RunMapMark(new MapMarkOperation
		{
			Type = EMapOperationType.RemoveTreasureBoxSlot,
			MarkType = EMarkType.TreasureBoxDetector,
			MarkId = CS_0024_003C_003E8__locals4.markId,
			IsValidate = isValidate,
			Execute = execute
		});
	}

	private void AddTemporaryTeleportRequest(MapExploreToolUsingInfo usingInfo, TExploreToolResponseCallBack callback)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (OnlineModel.Instance.GetIsTeamModel() && !OnlineModel.Instance.GetIsMyTeam())
		{
			return;
		}
		AddTemporaryTeleportRequest val = new AddTemporaryTeleportRequest();
		val.Pos = usingInfo.Pos.ToProtocolVector();
		val.Rot = usingInfo.Rot.ToProtocolRotator();
		val.Area = AreaModel.Instance.GetCurrentAreaId();
		Net.Instance.Call((ERequestMessageId)16085, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AddTemporaryTeleportResponse val2 = (AddTemporaryTeleportResponse)msg;
			if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 15513);
			}
			else
			{
				ExploreToolResponse response = new ExploreToolResponse
				{
					PhantomSkillId = ERouletteExploreId.临时传送,
					Content = new OneOf<AddTemporaryTeleportResponse, AddTreasureBoxSlotResponse, CheckUseSoundBoxSkillResponse, UseSoundBoxSkillResponse>(val2)
				};
				callback(response);
			}
		}), 0);
	}

	public void RemoveTemporaryTeleportRequest(long temporaryTeleportId, int markId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		RemoveTemporaryTeleportRequest val = new RemoveTemporaryTeleportRequest();
		val.TemporaryTeleportId = temporaryTeleportId;
		Net.Instance.Call((ERequestMessageId)21399, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			RemoveTemporaryTeleportResponse val2 = (RemoveTemporaryTeleportResponse)msg;
			if ((int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 27087);
			}
			else
			{
				MapModel.Instance.RemoveTemporaryTeleportInfo(markId);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CCheckUseSoundBoxSkillRequestAsync_003Ed__28))]
	public UniTask<IExploreToolResponse> CheckUseSoundBoxSkillRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckUseSoundBoxSkillRequestAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IExploreToolResponse>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckUseSoundBoxSkillRequestAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static MapExploreToolController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MapExploreToolController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapExploreToolController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
