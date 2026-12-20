using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.SimpleCombat._3_3Pinball.GameBase.SpawnObj;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.Comic;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.KuroSimpleCombat.PB;

public class PinballBattleSubController : KscSubControllerBase, IStaticVariableResetter
{
	private class AlwaysShowCursor : IExtraShowCursor
	{
		public bool IsShowCursor()
		{
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass140_0
	{
		public PinballResult result;

		public int levelId;

		public Nullable levelConfig;

		public bool isWin;

		public Dictionary<int, float> roles;

		public PinballSettleNotify notify;

		public PinballBattleSubController _003C_003E4__this;

		internal void _003COnPinballSettleAsync_003Eb__1(bool _, int _)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			if (notify.Win)
			{
				PinballLevelConfig value = levelConfig.Value;
				if (value.ShowRoleId > 0 && result.FirstPass && result.Score > 0)
				{
					UiManager instance = UiManager.Instance;
					EUiViewName pinballRoleGainView = EUiViewName.PinballRoleGainView;
					PinballRoleGainViewParam pinballRoleGainViewParam = new PinballRoleGainViewParam();
					value = levelConfig.Value;
					pinballRoleGainViewParam.RoleId = value.ShowRoleId;
					instance.OpenView(pinballRoleGainView, pinballRoleGainViewParam);
				}
			}
			_003C_003E4__this.ExitFixCamera();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBulletDt_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PinballBattleSubController pinballBattleSubController2 = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					string path = pinballBattleSubController.GetModel().GetBulletDtPath();
					ResourceSystem.Instance.LoadAsync<UDataTable>(path, (Action<UDataTable, string>)((UDataTable? asset, string _) =>
					{
						if (asset != null && ((UnrealObject)asset).IsValid())
						{
							pinballBattleSubController2.GetModel().BulletDataTable = asset;
						}
						else
						{
							Log.Instance.Error((ELogModule)335, (ELogAuthor)68, "加载子弹DT失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
						}
						promise.SetResult(true);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadBulletDt_003Ed__92>(ref val, ref this);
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
	private struct _003CLoadCurveAsync_003Ed__187 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string path;

		private Awaiter<UCurveFloat?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					CustomPromise<UCurveFloat?> promise = new CustomPromise<UCurveFloat>();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(path, (Action<UCurveFloat, string>)((UCurveFloat? result2, string _) =>
					{
						promise.SetResult(result2);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveAsync_003Ed__187>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CLoadDirectionItem_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballBattleSubController.LaunchDirectionItem = new PinballBattleLaunchDirectionItem();
					UniTask val = pinballBattleSubController.LaunchDirectionItem.CreateByResourceIdAsync("UiItem_LaunchBall");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDirectionItem_003Ed__104>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadFeverBarClass_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					CustomPromise<bool> promise = new CustomPromise<bool>();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)22), (Action)(() =>
					{
						promise.SetResult(true);
					}), "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadFeverBarClass_003Ed__102>(ref val, ref this);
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
	private struct _003CLoadFeverBarMaterial_003Ed__103 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				}
				PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
				int curLevelId = PinballModel.Instance.CurLevelId;
				if (curLevelId != 0)
				{
					Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(curLevelId);
					object obj;
					if (!pinballLevelConfigById.HasValue)
					{
						obj = null;
					}
					else
					{
						PinballLevelConfig valueOrDefault = pinballLevelConfigById.GetValueOrDefault();
						obj = valueOrDefault.FeverBarMaterialPath;
					}
					string path = (string)obj;
					if (!string.IsNullOrEmpty(path))
					{
						CustomPromise<bool> promise = new CustomPromise<bool>();
						ResourceSystem.Instance.LoadAsync<UMaterialInstance>(path, (Action<UMaterialInstance, string>)((UMaterialInstance? asset, string _) =>
						{
							if (asset != null && ((UnrealObject)asset).IsValid())
							{
								pinballBattleSubController.FeverBarMaterial = asset;
							}
							else
							{
								Log.Instance.Error((ELogModule)335, (ELogAuthor)68, "加载FeverBarMaterial失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
							}
							promise.SetResult(true);
						}), 100, "js_undefined");
						val = promise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadFeverBarMaterial_003Ed__103>(ref val, ref this);
							return;
						}
						goto IL_00fe;
					}
				}
				goto end_IL_0007;
				IL_00fe:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CLoadHeadStateCurve_003Ed__159 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected Obj, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					string stringConfig = ConfigCommonParamById.GetStringConfig("HeadStateScaleCurvePath");
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(stringConfig, (Action<UCurveFloat, string>)((UCurveFloat? res, string _) =>
					{
						if (res == null)
						{
							KscLog.Error(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "LoadHeadStateCurve失败", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							pinballBattleSubController.HeadStateScaleCurve = res;
						}
						promise.SetResult();
					}), 100, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadHeadStateCurve_003Ed__159>(ref val, ref this);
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
	private struct _003CLoadHeadStateDynamicBatchActor_003Ed__160 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_TowerDefenseHPDynamicBatch", UiLayer.Instance.WorldSpaceUiRootItem, GlobalData.World, (EResourceLoadPriority)100, "Ui.HeadStateUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadHeadStateDynamicBatchActor_003Ed__160>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				pinballBattleSubController.HeadStateDynamicBatchActor = (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null);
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
	private struct _003CLoadHeadStateViewActor_003Ed__161 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_FlipperMonsterHP", UiLayer.Instance.WorldSpaceUiRootItem, GlobalData.World, (EResourceLoadPriority)100, "Ui.HeadStateUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadHeadStateViewActor_003Ed__161>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				pinballBattleSubController.HeadStateViewActor = (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null);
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
	private struct _003CLoadLaunchBall_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballBattleSubController.LaunchBallItem = new UiPanelBase();
					UniTask val = pinballBattleSubController.LaunchBallItem.CreateByResourceIdAsync("UiItem_LaunchBall");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLaunchBall_003Ed__101>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLaunchCurves_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<(UCurveFloat, UCurveFloat)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<(UCurveFloat, UCurveFloat)> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("LaunchBallSpeedCurve");
					string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("LaunchBallDegCurve");
					val = UniTask.WhenAll<UCurveFloat, UCurveFloat>(pinballBattleSubController.LoadCurveAsync(resourcePath), pinballBattleSubController.LoadCurveAsync(resourcePath2)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UCurveFloat, UCurveFloat)>, _003CLoadLaunchCurves_003Ed__100>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(pinballBattleSubController.LaunchSpeedCurve, pinballBattleSubController.LaunchDegCurve) = val.GetResult();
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
	private struct _003CLoadRoleBornBuffDa_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					PinballBattleSubModel model = pinballBattleSubController.GetModel();
					List<PinballFormationRolePb> list2 = model.PreloadFormationData ?? new List<PinballFormationRolePb>();
					ref Nullable worldConfigCache = ref model.WorldConfigCache;
					object obj;
					if (!worldConfigCache.HasValue)
					{
						obj = null;
					}
					else
					{
						PinballWorldConfig valueOrDefault = worldConfigCache.GetValueOrDefault();
						obj = valueOrDefault.ComboEfficiencyBuffs();
					}
					Dictionary<int, float> dictionary = (Dictionary<int, float>)obj;
					int num2 = ((list2.Count > 0) ? list2[0].RoleId : 0);
					model.ComboEfficiency = 0f;
					for (int i = 0; i < list2.Count; i++)
					{
						PinballFormationRolePb val = list2[i];
						int roleId = val.RoleId;
						bool isLeader = i == 0 || num2 == 80850019;
						HashSet<int> roleBornBuffs = model.GetRoleBornBuffs(val, isLeader);
						if (roleBornBuffs == null)
						{
							continue;
						}
						model.RoleBornBuffsMap[roleId] = roleBornBuffs;
						HashSet<int>.Enumerator enumerator = roleBornBuffs.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								if (pinballBattleSubController.AddLoadBuffTask(current, list) && dictionary != null && dictionary.TryGetValue(current, out var value))
								{
									model.ComboEfficiency += value;
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					List<int> teamBuffList = model.TeamBuffList;
					if (teamBuffList != null)
					{
						List<int>.Enumerator enumerator2 = teamBuffList.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								int current2 = enumerator2.Current;
								pinballBattleSubController.AddLoadBuffTask(current2, list);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadRoleBornBuffDa_003Ed__98>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003CLoadShapeMaterialDt_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PinballBattleSubController pinballBattleSubController2 = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					string path = pinballBattleSubController.GetModel().GetShapeMaterialDtPath();
					ResourceSystem.Instance.LoadAsync<UDataTable>(path, (Action<UDataTable, string>)((UDataTable? asset, string _) =>
					{
						if (asset != null && ((UnrealObject)asset).IsValid())
						{
							pinballBattleSubController2.GetModel().ShapeMaterialDt = asset;
						}
						else
						{
							Log.Instance.Error((ELogModule)335, (ELogAuthor)68, "加载ShapeMaterial失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
						}
						promise.SetResult(true);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadShapeMaterialDt_003Ed__95>(ref val, ref this);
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
	private struct _003CLoadShapeWorldBoundsDa_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PinballBattleSubController pinballBattleSubController2 = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					string path = pinballBattleSubController.GetModel().GetWorldBoundsDaPath();
					ResourceSystem.Instance.LoadAsync<UKSC_DA_Shape2D_WorldBounds>(path, (Action<UKSC_DA_Shape2D_WorldBounds, string>)((UKSC_DA_Shape2D_WorldBounds? asset, string _) =>
					{
						if (asset != null && ((UnrealObject)asset).IsValid())
						{
							pinballBattleSubController2.GetModel().ShapeWorldBoundsDa = asset;
						}
						else
						{
							Log.Instance.Error((ELogModule)335, (ELogAuthor)68, "加载ShapeWorldBoundsDa失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
						}
						promise.SetResult(true);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadShapeWorldBoundsDa_003Ed__94>(ref val, ref this);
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
	private struct _003CLoadShapeWorldDa_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PinballBattleSubController pinballBattleSubController2 = _003C_003E4__this;
					CustomPromise<bool> promise = new CustomPromise<bool>();
					string path = pinballBattleSubController.GetModel().GetWorldDaPath();
					ResourceSystem.Instance.LoadAsync<UKSC_DA_Shape2D_World>(path, (Action<UKSC_DA_Shape2D_World, string>)((UKSC_DA_Shape2D_World? asset, string _) =>
					{
						if (asset != null && ((UnrealObject)asset).IsValid())
						{
							pinballBattleSubController2.GetModel().ShapeWorldDa = asset;
						}
						else
						{
							Log.Instance.Error((ELogModule)335, (ELogAuthor)68, "加载ShapeWorldDa失败", new ReadOnlySpan<(string, object)>(("Path", (object)path)));
						}
						promise.SetResult(true);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadShapeWorldDa_003Ed__93>(ref val, ref this);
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
	private struct _003CLoadShowBuffDa_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int[] pinballBroadcastBuffIdAll = PinballConfig.Instance.GetPinballBroadcastBuffIdAll();
					if (pinballBroadcastBuffIdAll != null && pinballBroadcastBuffIdAll.Length != 0)
					{
						int[] array = pinballBroadcastBuffIdAll;
						foreach (int buffId in array)
						{
							pinballBattleSubController.AddLoadBuffTask(buffId, list);
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadShowBuffDa_003Ed__96>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadSummonBuffDa_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					IReadOnlyList<PinballCreature> allCreatureConfigs = PinballBattleConfig.Instance.GetAllCreatureConfigs();
					if (allCreatureConfigs != null)
					{
						IEnumerator<PinballCreature> enumerator = allCreatureConfigs.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								PinballCreature current = enumerator.Current;
								int summonBuffId = current.SummonBuffId;
								if (summonBuffId != 0)
								{
									pinballBattleSubController.AddLoadBuffTask(summonBuffId, list);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSummonBuffDa_003Ed__97>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPinballSettleAsync_003Ed__140 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleNotify notify;

		public PinballBattleSubController _003C_003E4__this;

		private _003C_003Ec__DisplayClass140_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass140_0();
					_003C_003E8__1.notify = notify;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					if (!UiManager.Instance.IsViewOpen(EUiViewName.PinballBattlePauseView))
					{
						goto IL_00cb;
					}
					pinballBattleSubController.CanOpenSettleResultPromise = new CustomPromise();
					UniTask promise = pinballBattleSubController.CanOpenSettleResultPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPinballSettleAsync_003Ed__140>(ref val, ref this);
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
				pinballBattleSubController.CanOpenSettleResultPromise = null;
				goto IL_00cb;
				IL_00cb:
				_003C_003E8__1.result = _003C_003E8__1.notify.Result;
				_003C_003E8__1.levelId = _003C_003E8__1.result.LevelId;
				_003C_003E8__1.levelConfig = PinballConfig.Instance.GetPinballLevelConfigById(_003C_003E8__1.levelId);
				_003C_003E8__1.roles = new Dictionary<int, float>();
				float num2 = 0f;
				IEnumerator<PinballResultRolePb> enumerator = _003C_003E8__1.result.RolePbs.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						float num3 = enumerator.Current.Damage;
						num2 += num3;
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				Dictionary<int, float> dictionary = new Dictionary<int, float>();
				float num4 = 0f;
				enumerator = _003C_003E8__1.result.RolePbs.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						PinballResultRolePb current = enumerator.Current;
						float roleContribution = pinballBattleSubController.GetModel().GetRoleContribution(current, num2);
						num4 += roleContribution;
						_003C_003E8__1.roles[current.RoleId] = 0f;
						dictionary[current.RoleId] = roleContribution;
					}
				}
				finally
				{
					if (num < 0)
					{
						enumerator?.Dispose();
					}
				}
				if (num4 > 0f)
				{
					enumerator = _003C_003E8__1.result.RolePbs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PinballResultRolePb current2 = enumerator.Current;
							float value = (dictionary.TryGetValue(current2.RoleId, out var value2) ? value2 : 0f) / num4;
							_003C_003E8__1.roles[current2.RoleId] = value;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
				}
				_003C_003E8__1.isWin = _003C_003E8__1.notify.Win;
				PinballLevelConfig value3 = _003C_003E8__1.levelConfig.Value;
				if (value3.Type == 2)
				{
					_003C_003E8__1.isWin = true;
				}
				if (_003C_003E8__1.isWin)
				{
					UKSC_Shape2D_World? shapeWorld = pinballBattleSubController.ShapeWorld;
					if (shapeWorld != null)
					{
						shapeWorld.SetVictory();
					}
				}
				UniTaskExtensions.Forget(pinballBattleSubController.OpenSettleViewAsync(_003C_003E8__1.isWin, openSettleView));
				pinballBattleSubController.StopAllTimerTask();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult();
			void openSettleView()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				List<bool> list = new List<bool>();
				foreach (int item in ((_003C_003Ec__DisplayClass140_0)(object)this).result.StarInfo)
				{
					list.Add(item != 0);
				}
				PinballSettleResultViewParam pinballSettleResultViewParam = new PinballSettleResultViewParam
				{
					LevelId = ((_003C_003Ec__DisplayClass140_0)(object)this).levelId
				};
				PinballLevelConfig value4 = ((_003C_003Ec__DisplayClass140_0)(object)this).levelConfig.Value;
				pinballSettleResultViewParam.LevelType = (EPinballLevelShowType)value4.Type;
				pinballSettleResultViewParam.IsWin = ((_003C_003Ec__DisplayClass140_0)(object)this).isWin;
				pinballSettleResultViewParam.MostValuablePlayerRoleId = ((_003C_003Ec__DisplayClass140_0)(object)this).result.MvpRoleId;
				pinballSettleResultViewParam.Roles = ((_003C_003Ec__DisplayClass140_0)(object)this).roles;
				pinballSettleResultViewParam.StarInfo = list.ToArray();
				pinballSettleResultViewParam.Score = (PinballModel.Instance?.ActivityData?.GetLevelData(((_003C_003Ec__DisplayClass140_0)(object)this).levelId)?.LevelScore).GetValueOrDefault();
				pinballSettleResultViewParam.IsFirstPass = ((_003C_003Ec__DisplayClass140_0)(object)this).result.FirstPass;
				PinballSettleResultViewParam param = pinballSettleResultViewParam;
				UiManager.Instance.OpenView(EUiViewName.PinballSettleResultView, param, (bool _, int _) =>
				{
					//IL_0013: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					//IL_0054: Unknown result type (might be due to invalid IL or missing references)
					//IL_0059: Unknown result type (might be due to invalid IL or missing references)
					if (((_003C_003Ec__DisplayClass140_0)(object)this).notify.Win)
					{
						PinballLevelConfig value5 = ((_003C_003Ec__DisplayClass140_0)(object)this).levelConfig.Value;
						if (value5.ShowRoleId > 0 && ((_003C_003Ec__DisplayClass140_0)(object)this).result.FirstPass && ((_003C_003Ec__DisplayClass140_0)(object)this).result.Score > 0)
						{
							UiManager instance = UiManager.Instance;
							EUiViewName pinballRoleGainView = EUiViewName.PinballRoleGainView;
							PinballRoleGainViewParam pinballRoleGainViewParam = new PinballRoleGainViewParam();
							value5 = ((_003C_003Ec__DisplayClass140_0)(object)this).levelConfig.Value;
							pinballRoleGainViewParam.RoleId = value5.ShowRoleId;
							instance.OpenView(pinballRoleGainView, pinballRoleGainViewParam);
						}
					}
					((_003C_003Ec__DisplayClass140_0)(object)this)._003C_003E4__this.ExitFixCamera();
				});
				((_003C_003Ec__DisplayClass140_0)(object)this)._003C_003E4__this.ClearGame();
			}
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
	private struct _003COpenSettleViewAsync_003Ed__142 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		public bool isWin;

		public Action openSettleView;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (!ComicController.Instance.IsFadeBeforeHide)
					{
						goto IL_00b1;
					}
					pinballBattleSubController.CanRequestSettlePromise = new CustomPromise();
					EventSystem.Instance.Once(EEventName.OnBlackFadeScreenFinish, pinballBattleSubController.OnBlackFadeScreenFinish);
					UniTask promise = pinballBattleSubController.CanRequestSettlePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenSettleViewAsync_003Ed__142>(ref val, ref this);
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
				pinballBattleSubController.CanRequestSettlePromise = null;
				goto IL_00b1;
				IL_00b1:
				if (isWin)
				{
					PinballController.Instance?.ShowSuccessTips(openSettleView);
				}
				else
				{
					PinballController.Instance?.ShowFailureTips(openSettleView);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadAsync_003Ed__90 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016f;
					}
					val2 = ((KscSubControllerBase)pinballBattleSubController).PreloadAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadAsync_003Ed__90>(ref val, ref this);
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
				val2 = UniTask.WhenAll(new UniTask[12]
				{
					pinballBattleSubController.LoadBulletDt(),
					pinballBattleSubController.LoadShapeWorldDa(),
					pinballBattleSubController.LoadShapeWorldBoundsDa(),
					pinballBattleSubController.LoadShapeMaterialDt(),
					pinballBattleSubController.LoadLaunchCurves(),
					pinballBattleSubController.LoadLaunchBall(),
					pinballBattleSubController.LoadFeverBarClass(),
					pinballBattleSubController.LoadFeverBarMaterial(),
					pinballBattleSubController.LoadDirectionItem(),
					pinballBattleSubController.LoadSummonBuffDa(),
					pinballBattleSubController.LoadRoleBornBuffDa(),
					pinballBattleSubController.LoadShowBuffDa()
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadAsync_003Ed__90>(ref val, ref this);
					return;
				}
				goto IL_016f;
				IL_016f:
				val.GetResult();
				pinballBattleSubController.IsPreloadFinish = true;
				pinballBattleSubController.TryInitShapeWorld();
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
	private struct _003CRestart_003Ed__150 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleSubController _003C_003E4__this;

		public List<int> roleIdList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected Obj, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattleSubController pinballBattleSubController = _003C_003E4__this;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					pinballBattleSubController.ExitFixCamera();
					PinballQuitRequest val = PinballQuitRequest.Create();
					val.Payload = pinballBattleSubController.GetModel().GetPayloadData();
					val.NeedNotify = false;
					val2 = Net.Instance.CallAsync((ERequestMessageId)19357, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRestart_003Ed__150>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				PinballQuitResponse val3 = (PinballQuitResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, 22483);
					}
					PinballBattleSubModel model = pinballBattleSubController.GetModel();
					int levelId = model.LevelId;
					Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
					if (!pinballLevelConfigById.HasValue)
					{
						Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "Restart,关卡配置为空", new ReadOnlySpan<(string, object)>(("levelId", (object)levelId)));
					}
					else
					{
						PinballLevelConfig value = pinballLevelConfigById.Value;
						List<int> list;
						if (value.TrailRoleLength > 0)
						{
							list = new List<int>();
						}
						else if (roleIdList != null)
						{
							list = roleIdList;
						}
						else
						{
							list = new List<int>();
							if (model.FormationData != null)
							{
								List<PinballFormationRolePb>.Enumerator enumerator = model.FormationData.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										PinballFormationRolePb current = enumerator.Current;
										list.Add(current.RoleId);
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
						}
						RequestEnterInst(levelId, list);
					}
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

	private static int[]? PlayerEntityKeys;

	private static Stat? UpdateStat;

	public static bool EnableSpineParallelUpdate;

	public static bool EnableSpineShadow;

	public const int PINBALL_TEAM_PLAYER_ENTITY_KEY = 10001;

	private const int TEAM_PLAYER_ATTR_ID = 1001;

	private const int MAX_FORMATION_ROLES = 3;

	private const float BASE_ASPECT_RATIO = 1.7777778f;

	private const string SCENE_BG_ACTOR_TAG = "Background";

	private const string BG_MAT_TEX_PARAM_NAME = "Background";

	private const int GAME_SYNC_INTERVAL = 10000;

	private const int GAME_SYNC_REJECT_TIME = 5000;

	private const int LAUNCH_WAY_SPLINE_ID = 319850000;

	private FVectorDouble EntityHidePosition = new FVectorDouble(0.0, 0.0, 0.0);

	private const string FORCE_SHOW_CURSOR_TAG = "PinballBattleInstanceForceShowCursor";

	private const int DASH_SKILL_INDEX = 1;

	private const int MAIN_SKILL_INDEX = 0;

	private const int DEATHRATTLE_ADD_BUFF_TYPE = 2;

	private const int EFFECT_TYPE_ALLY = 1;

	private const int EFFECT_TYPE_ENEMY = 2;

	private const int ROLE_ID_FEIXUE = 80850019;

	private readonly PinballBattlePlayerHpHandle PlayerHpHandle = new PinballBattlePlayerHpHandle();

	private readonly PinballBattleEntityRedirectFilter EntityRedirectFilter = new PinballBattleEntityRedirectFilter();

	private int CreatureIdCounter;

	private UKSC_Shape2D_World? ShapeWorld;

	private AKSC_Shape2D_Entity_Bar? KscEntityLeftBar;

	private AKSC_Shape2D_Entity_Bar? KscEntityRightBar;

	private BP_Fever_Bar_C? FeverBar;

	private PinballBattleFeverBarController? FeverBarController;

	private PinballBattlePlayerBarController? LeftBarController;

	private PinballBattlePlayerBarController? RightBarController;

	private float GroundPositionZ;

	private Vector WorldOrigin = Vector.Create();

	private Transform WorldOriginTransform = Transform.Create();

	private Transform BornTransform = Transform.Create();

	private Vector InitLocation = Vector.Create();

	private bool IsShapeWorldReady;

	private bool IsInFixCamera;

	private bool IsInitShapeWorld;

	private bool IsPreloadFinish;

	private bool IsMapLoadFinish;

	public AKSC_Shape2D_Entity_TeamPlayer? KscTeamPlayer;

	private int[] KscPlayerEntityIds = Array.Empty<int>();

	private AKSC_Shape2D_Entity_Player[] KscPlayerEntities = Array.Empty<AKSC_Shape2D_Entity_Player>();

	private int KscPlayerInitCount;

	private bool IsFormationDataReady;

	private bool IsInitKscPlayerEntities;

	private bool NeedSendLaunchRequest;

	private TMap<int, int>? DamageInfo;

	private TArray<FKSC_Shape2D_DamageTotalInfo>? DamageTotalInfo;

	private bool IsFirstLaunch;

	private FOnWorldUpdateOnce? WorldUpdateOnceDelegateRef;

	private FOnKSCEntitySummon? KscEntitySummonDelegateRef;

	private FOnRelaunchPlayer? RelaunchPlayerDelegateRef;

	private FOnTeamAllDead? TeamAllDeadDelegateRef;

	private HashSet<int>? PendingLoadBuffs;

	private int CachedShowFlagTonemapper;

	private int CachedScreenSizeCullRatioFactor;

	private int CachedAntiAliasing;

	private UMaterialInstanceDynamic? BgDynamicMat;

	private UMaterialInstance? FeverBarMaterial;

	private TimerHandle? PayloadSyncTimerHandle;

	private double LastSyncRealTimeMs;

	private UCurveFloat? LaunchSpeedCurve;

	private UCurveFloat? LaunchDegCurve;

	private UiPanelBase? LaunchBallItem;

	private PinballBattleLaunchDirectionItem? LaunchDirectionItem;

	private PinballBattleLaunchDirectionController? LaunchDirectionController;

	private bool AlreadyRequestBonusWin;

	private CustomPromise? CanRequestSettlePromise;

	private CustomPromise? CanOpenSettleResultPromise;

	private float BaseFov;

	public PinballBattleLaunchPhaseController? LaunchPhaseController;

	private readonly List<Delegate> RoleSkillDelegateList = new List<Delegate>();

	private readonly List<Delegate> PlayerStateChangeDelegateList = new List<Delegate>();

	private FOnShape2DSkillStateChange? BossSkillStateChangeDelegate;

	private TimerHandle? AutoLaunchTimer;

	private bool IsFormationTestMode => CreatureModel.Instance?.GetInstanceId() == 9801;

	static PinballBattleSubController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PlayerEntityKeys = new int[3] { 5001, 4001, 4017 };
		UpdateStat = Stat.Create("PinballBattleSubController.Update", "", "");
		EnableSpineParallelUpdate = false;
		EnableSpineShadow = true;
	}

	public static void ResetStaticDefaultValue()
	{
		PlayerEntityKeys = null;
		UpdateStat = null;
		EnableSpineParallelUpdate = false;
		EnableSpineShadow = false;
	}

	protected override void CreateModel()
	{
		SubModel = new PinballBattleSubModel();
	}

	public PinballBattleSubModel GetModel()
	{
		return SubModel as PinballBattleSubModel;
	}

	public override bool IsTargetMap(int instSubType)
	{
		return instSubType == 45;
	}

	protected override UClass? GetKscWorldClass()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return TWeakObjectPtr<UClass>.op_Implicit(ClassExtension.ToWeakClass(UKSC_Shape2D_World.StaticClass()));
	}

	protected override KscCollisionAlgorithmConfig? GetCollisionAlgorithmConfig()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return new KscCollisionAlgorithmConfig
		{
			AlgorithmClass = TWeakObjectPtr<UClass>.op_Implicit(ClassExtension.ToWeakClass(UKuroFastCollisionAlgorithm_PhysicalGrid.StaticClass())),
			TickEnabled = false
		};
	}

	protected override void OnInitMap()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		FDamageConfig val = new FDamageConfig();
		val.AtkDamageId = 331;
		val.SpecialElement1DamageId = 331;
		val.SpecialElement2DamageId = 332;
		val.SpecialElement3DamageId = 333;
		val.SpecialElement4DamageId = 334;
		val.SpecialElement5DamageId = 335;
		val.CureDamageId = 336;
		val.ShieldDamageId = 337;
		val.EnableCompactNumberFormat = true;
		val.DamageFormatType = (EDamageFormatType)1;
		DamageUiController.Instance.SetUeDamageConfig(val);
	}

	protected override void OnMapLoaded()
	{
		IsMapLoadFinish = true;
		InitBulletWorld();
		InitLevelConfig();
		AddTreeListener();
		TryInitShapeWorld();
	}

	private void InitLevelConfig()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		int curLevelId = PinballModel.Instance.CurLevelId;
		if (curLevelId == 0)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)91, "PinballBattleSubController OnWorldDone levelId is 0", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PinballBattleSubModel model = GetModel();
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(curLevelId);
		PinballLevelConfig value = pinballLevelConfigById.Value;
		if (value.Type == 2)
		{
			List<float> list = new List<float>();
			value = pinballLevelConfigById.Value;
			foreach (int key in value.ScoreLevelReward().Keys)
			{
				list.Add(key);
			}
			model.SetLevelScoreTargetList(list);
		}
		model.SetLevelConfig(pinballLevelConfigById);
	}

	protected override void OnWorldDone()
	{
		PlayerHpHandle.Init();
		KscHeadStateData kscPlayerHeadStateData = GetModel().KscPlayerHeadStateData;
		if (kscPlayerHeadStateData != null)
		{
			PlayerHpHandle.OnPlayerHpChange(kscPlayerHeadStateData);
		}
		InitAttrBounds();
		InitDamageConfigsNew();
		if (IsFormationTestMode)
		{
			TempInitKscEntities();
		}
		TempInitCamera();
		InitBackgroundMaterial();
		RefreshCameraFov();
		SetShapeWorldReady();
		CachedShowFlagTonemapper = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.KuroBloomEnable");
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroBloomEnable 0", (APlayerController)null);
		CachedScreenSizeCullRatioFactor = UKismetSystemLibrary.GetConsoleVariableIntValue("r.ScreenSizeCullRatioFactor");
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenSizeCullRatioFactor 0", (APlayerController)null);
		CachedAntiAliasing = UKismetSystemLibrary.GetConsoleVariableIntValue("r.DefaultFeature.AntiAliasing");
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DefaultFeature.AntiAliasing 0", (APlayerController)null);
		InputExtraShowCursorCenter.Instance.RegisterExtraRefreshData("PinballBattleInstanceForceShowCursor", new AlwaysShowCursor());
		CreateLaunchController();
		TArray<int> val = new TArray<int>();
		int[] pinballBroadcastBuffIdAll = PinballConfig.Instance.GetPinballBroadcastBuffIdAll();
		if (pinballBroadcastBuffIdAll != null)
		{
			int[] array = pinballBroadcastBuffIdAll;
			foreach (int num in array)
			{
				val.Add(num);
			}
		}
		UKSC_Shape2D_World? shapeWorld = ShapeWorld;
		if (shapeWorld != null)
		{
			((UKSC_World)shapeWorld).SetBroadcastBuffIdList(ref val);
		}
	}

	protected override void OnWorldReset()
	{
		ClearBulletWorld();
		KscEntityLeftBar = null;
		KscEntityRightBar = null;
		LeftBarController?.Destroy();
		RightBarController?.Destroy();
		LeftBarController = null;
		RightBarController = null;
		FeverBarController?.Destroy();
		FeverBarController = null;
		BP_Fever_Bar_C? feverBar = FeverBar;
		if (feverBar != null)
		{
			((AActor)feverBar).K2_DestroyActor();
		}
		FeverBar = null;
		FeverBarMaterial = null;
		KscTeamPlayer = null;
		KscPlayerEntities = Array.Empty<AKSC_Shape2D_Entity_Player>();
		RemoveTreeListener();
		PlayerHpHandle.Clear();
		DamageInfo = null;
		PendingLoadBuffs = null;
		if (KscEntitySummonDelegateRef != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new _003C_003EA_007B00000018_007D<FTransformDouble, TArray<FKSC_SpawnEntity>, int>(OnKscEntitySummon));
			KscEntitySummonDelegateRef = null;
		}
		if (RelaunchPlayerDelegateRef != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnRelaunchPlayer));
			RelaunchPlayerDelegateRef = null;
		}
		if (TeamAllDeadDelegateRef != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnTeamAllDead));
			TeamAllDeadDelegateRef = null;
		}
		if (WorldUpdateOnceDelegateRef != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnWorldUpdateOnce));
			WorldUpdateOnceDelegateRef = null;
		}
		ClearTotalDelegateList();
		UKSC_Shape2D_World? shapeWorld = ShapeWorld;
		if (shapeWorld != null)
		{
			shapeWorld.ClearDamageInfo();
		}
		UKSC_Shape2D_World? shapeWorld2 = ShapeWorld;
		if (shapeWorld2 != null)
		{
			shapeWorld2.ClearDamageTotalInfo();
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.KuroBloomEnable {CachedShowFlagTonemapper}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.ScreenSizeCullRatioFactor {CachedScreenSizeCullRatioFactor}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.DefaultFeature.AntiAliasing {CachedAntiAliasing}", (APlayerController)null);
		StopAllTimerTask();
		LastSyncRealTimeMs = 0.0;
		IsInitKscPlayerEntities = false;
		IsFormationDataReady = false;
		IsShapeWorldReady = false;
		LaunchPhaseController?.Destroy();
		LaunchPhaseController = null;
		LaunchBallItem?.Destroy();
		LaunchBallItem = null;
		LaunchDirectionController?.Destroy();
		LaunchDirectionController = null;
		LaunchDirectionItem?.Destroy();
		LaunchDirectionItem = null;
		AlreadyRequestBonusWin = false;
		IsInFixCamera = false;
		IsInitShapeWorld = false;
		IsPreloadFinish = false;
		IsMapLoadFinish = false;
		ShapeWorld = null;
		InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData("PinballBattleInstanceForceShowCursor");
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("PinballPreReset");
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)RefreshCameraFov);
		EventSystem.Instance.Add<int>(EEventName.OnPinballScoreChanged, OnScoreChanged);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)RefreshCameraFov);
		EventSystem.Instance.Remove<int>(EEventName.OnPinballScoreChanged, OnScoreChanged);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	protected override void OnTick(float delta)
	{
		UpdateDamageInfo();
		UpdateDamageTotalInfo();
		UpdateCombo();
		LeftBarController?.Update();
		RightBarController?.Update();
		LaunchPhaseController?.Tick(delta);
		LaunchDirectionController?.Update(KscEntityLeftBar, KscEntityRightBar);
	}

	[AsyncStateMachine(typeof(_003CPreloadAsync_003Ed__90))]
	public override UniTask PreloadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadAsync_003Ed__90 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadAsync_003Ed__90>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryInitShapeWorld()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPreloadFinish || !IsMapLoadFinish || IsInitShapeWorld)
		{
			return;
		}
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		UKSC_Shape2D_World val = (UKSC_Shape2D_World)(object)((kscWorld is UKSC_Shape2D_World) ? kscWorld : null);
		if (val == null)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)68, (UObject?)(object)KscEnv.Instance.KscWorld, "TryInitShapeWorld 初始化失败, World不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsInitShapeWorld = true;
		ShapeWorld = val;
		Nullable val2 = GameModeModel.Instance?.BornLocation;
		if (val2.HasValue)
		{
			Vector worldOrigin = WorldOrigin;
			Nullable val3 = val2;
			worldOrigin.FromConfigVector(val3.HasValue ? Vector.op_Implicit(val3.GetValueOrDefault()) : null);
			WorldOriginTransform.SetLocation((IVector)(object)WorldOrigin);
		}
		FVectorDouble val4 = WorldOrigin.ToUeVector(false);
		val.SetWorldOrigin(ref val4);
		UKSC_DA_Shape2D_World shapeWorldDa = GetModel().ShapeWorldDa;
		if (shapeWorldDa != null)
		{
			val.SetShape2DWorldDA(shapeWorldDa);
			InitLocation.X = (double)shapeWorldDa.InitLocation.X + WorldOrigin.X;
			InitLocation.Y = (double)shapeWorldDa.InitLocation.Y + WorldOrigin.Y;
		}
		UKSC_DA_Shape2D_WorldBounds shapeWorldBoundsDa = GetModel().ShapeWorldBoundsDa;
		if (shapeWorldBoundsDa != null)
		{
			((UKSC_World)val).SetWorldBounds((UKSC_DA_WorldBounds)(object)shapeWorldBoundsDa);
			GroundPositionZ = ((UKSC_DA_WorldBounds)shapeWorldBoundsDa).GroundPositionZ + (float)WorldOrigin.Z;
			InitLocation.Z = GroundPositionZ;
			Vector location = WorldOriginTransform.GetLocation();
			location.Z = GroundPositionZ;
			WorldOriginTransform.SetLocation((IVector)(object)location);
		}
		BornTransform.SetLocation((IVector)(object)InitLocation);
		UDataTable shapeMaterialDt = GetModel().ShapeMaterialDt;
		if (shapeMaterialDt != null)
		{
			val.SetShapeMaterialDT(shapeMaterialDt);
		}
		UDataTable bulletDataTable = GetModel().BulletDataTable;
		UBulletWorld val5 = BulletModel.Instance?.GetKuroBulletWorld();
		if (val5 != null && bulletDataTable != null)
		{
			val5.AddCommonBulletDataTable(bulletDataTable);
		}
		foreach (var (num2, val7) in GetModel().LoadedBuffDaMap)
		{
			((UKSC_World)val).LoadedBuffDa.Add(val7, num2);
		}
		KscEntitySummonDelegateRef = DelegateUtils.ToManualReleaseDelegate<FOnKSCEntitySummon>((Delegate)new _003C_003EA_007B00000018_007D<FTransformDouble, TArray<FKSC_SpawnEntity>, int>(OnKscEntitySummon));
		RelaunchPlayerDelegateRef = DelegateUtils.ToManualReleaseDelegate<FOnRelaunchPlayer>((Delegate)new Action(OnRelaunchPlayer));
		TeamAllDeadDelegateRef = DelegateUtils.ToManualReleaseDelegate<FOnTeamAllDead>((Delegate)new Action(OnTeamAllDead));
		((UKSC_World)val).AssignKSCEntitySummon(ref KscEntitySummonDelegateRef);
		val.AssignRelaunchPlayer(ref RelaunchPlayerDelegateRef);
		val.AssignTeamAllDead(ref TeamAllDeadDelegateRef);
	}

	[AsyncStateMachine(typeof(_003CLoadBulletDt_003Ed__92))]
	protected UniTask LoadBulletDt()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBulletDt_003Ed__92 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBulletDt_003Ed__92>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadShapeWorldDa_003Ed__93))]
	protected UniTask LoadShapeWorldDa()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadShapeWorldDa_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadShapeWorldDa_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadShapeWorldBoundsDa_003Ed__94))]
	protected UniTask LoadShapeWorldBoundsDa()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadShapeWorldBoundsDa_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadShapeWorldBoundsDa_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadShapeMaterialDt_003Ed__95))]
	protected UniTask LoadShapeMaterialDt()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadShapeMaterialDt_003Ed__95 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadShapeMaterialDt_003Ed__95>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadShowBuffDa_003Ed__96))]
	protected UniTask LoadShowBuffDa()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadShowBuffDa_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadShowBuffDa_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSummonBuffDa_003Ed__97))]
	protected UniTask LoadSummonBuffDa()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSummonBuffDa_003Ed__97 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSummonBuffDa_003Ed__97>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRoleBornBuffDa_003Ed__98))]
	protected UniTask LoadRoleBornBuffDa()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRoleBornBuffDa_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRoleBornBuffDa_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool AddLoadBuffTask(int buffId, List<UniTask> outTasks)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (PendingLoadBuffs == null)
		{
			PendingLoadBuffs = new HashSet<int>();
		}
		else if (PendingLoadBuffs.Contains(buffId))
		{
			return false;
		}
		Nullable config = ConfigKSCBuffById.GetConfig(buffId, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			KSCBuff valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.AssetPath;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		CustomPromise promise = new CustomPromise();
		ResourceSystem.Instance.LoadAsync<UKSC_DA_Buff>(text, (Action<UKSC_DA_Buff, string>)((UKSC_DA_Buff? daBuff, string _) =>
		{
			if (daBuff != null)
			{
				GetModel().LoadedBuffDaMap[buffId] = daBuff;
			}
			promise.SetResult();
		}), 100, "js_undefined");
		outTasks.Add(promise.Promise);
		PendingLoadBuffs.Add(buffId);
		return true;
	}

	[AsyncStateMachine(typeof(_003CLoadLaunchCurves_003Ed__100))]
	private UniTask LoadLaunchCurves()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLaunchCurves_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLaunchCurves_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadLaunchBall_003Ed__101))]
	private UniTask LoadLaunchBall()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLaunchBall_003Ed__101 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLaunchBall_003Ed__101>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadFeverBarClass_003Ed__102))]
	protected UniTask LoadFeverBarClass()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadFeverBarClass_003Ed__102 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadFeverBarClass_003Ed__102>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadFeverBarMaterial_003Ed__103))]
	protected UniTask LoadFeverBarMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadFeverBarMaterial_003Ed__103 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadFeverBarMaterial_003Ed__103>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadDirectionItem_003Ed__104))]
	private UniTask LoadDirectionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDirectionItem_003Ed__104 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDirectionItem_003Ed__104>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		KscEntityHandle kscEntityHandle = GetModel().GetKscEntityHandle(context.CreatureDataId);
		if (kscEntityHandle?.KscEntity != null)
		{
			SetSpineCompTickEnabled(kscEntityHandle.KscEntity, enabled: false);
		}
		if (GetModel().GetEntity((int)context.CreatureDataId) != null)
		{
			SimpleCombatEntityDieContext val = SimpleCombatEntityDieContext.Create();
			Vector val2 = Vector.Create();
			val2.X = (float)context.Location.X;
			val2.Y = (float)context.Location.Y;
			val2.Z = (float)context.Location.Z;
			val.DiePos = val2;
			Nullable dynamicFName = FNameUtil.GetDynamicFName(((object)context.ReasonName/*cast due to constrained. prefix*/).ToString());
			FName dead = KscEntityRemoveReason.Dead;
			if (dynamicFName.HasValue && dynamicFName.GetValueOrDefault() == dead)
			{
				TryTriggerDeathrattle((int)context.CreatureDataId);
				PinballEntityKilledCtxPb val3 = PinballEntityKilledCtxPb.Create();
				val3.EntityId = context.KillerId;
				val.PinballEntityKilledCtx = val3;
				protoContexts[context.CreatureDataId] = val;
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("creatureDataId", context.CreatureDataId);
				buffer[1] = ("reasonName", context.ReasonName);
				instance.Error((ELogModule)335, (ELogAuthor)91, "移除星弹奇游实体失败: 未处理移除原因", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public override void InitPropertyConfigs()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (GetModel() == null)
		{
			return;
		}
		IReadOnlyList<PinballAttr> allAttrConfigs = PinballBattleConfig.Instance.GetAllAttrConfigs();
		if (allAttrConfigs != null)
		{
			foreach (PinballAttr item in allAttrConfigs)
			{
				PinballAttr current = item;
				GetModel().PinballPropertyConfigs[current.Id] = current;
			}
		}
		GetModel().InitMonsterAttrConfigs();
	}

	public override Dictionary<EKSC_AttrType, float> GetAttrsDefault(int propertyId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EKSC_AttrType, float> dictionary = new Dictionary<EKSC_AttrType, float>();
		if (GetModel().PinballPropertyConfigs.TryGetValue(propertyId, out var value))
		{
			GetModel().GetCommonAttrs(dictionary, value);
			return dictionary;
		}
		if (GetModel().PinballMonsterAttrConfigs.TryGetValue(propertyId, out Dictionary<EKSC_AttrType, float> value2))
		{
			return value2;
		}
		return dictionary;
	}

	public override void InitDamageConfigs()
	{
	}

	private void InitDamageConfigsNew()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected Obj, but got Unknown
		UKSC_Shape2D_World shapeWorld = ShapeWorld;
		if (shapeWorld == null)
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)68, (UObject?)(object)KscEnv.Instance.KscWorld, "InitDamageConfigsNew failed, No World", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IReadOnlyList<PinballDamage> allDamageConfigs = PinballBattleConfig.Instance.GetAllDamageConfigs();
		if (allDamageConfigs == null)
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)68, (UObject?)(object)KscEnv.Instance.KscWorld, "InitDamageConfigsNew failed, No Configs", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKSC_DamageId damageData = ((UKSC_World)shapeWorld).DamageData;
		if (damageData == null || !((UnrealObject)damageData).IsValid())
		{
			KscLog.Error(KscLog.EModule.Load, (ELogAuthor)68, (UObject?)(object)KscEnv.Instance.KscWorld, "InitDamageIdConfig failed, No DamageData", default(ReadOnlySpan<(string, object)>));
			return;
		}
		((UKSC_World)shapeWorld).SetDamageHandler(TSubclassOf<UKSC_DamageHandler>.op_Implicit(UKSC_DamageHandler_WF.StaticClass()));
		Dictionary<int, FKSCDamage> damageIds = Model.DamageIds;
		foreach (PinballDamage item in allDamageConfigs)
		{
			PinballDamage current = item;
			FKSCDamage val = new FKSCDamage();
			val.DamageID = (int)current.Id;
			val.CalculateType = (EKSC_CalculateType)(byte)current.CalculateType;
			val.Element = (EKSC_Element)(byte)current.Element;
			val.Amplify = (float)current.Amplify * 0.0001f;
			val.RelatedProperty = (EKSC_AttrType)(byte)current.RelatedProperty;
			damageIds[(int)current.Id] = val;
			damageData.AddDamageData((int)current.Id, ref val);
			FKSC_Shape2D_DamageEffect val2 = new FKSC_Shape2D_DamageEffect
			{
				IsRecordedCombo = (current.IsRecordedCombo == 1),
				RecoverSkillEnergy = current.RecoverSkillEnergy,
				RecoverSprintEnergy = current.RecoverSprintEnergy,
				RecoverFeverEnergy = current.RecoverFeverEnergy,
				IsRecoverTeamSkillEnergy = (current.IsRecoverTeamSkillEnergy == 1)
			};
			shapeWorld.AddDamageEffectData((int)current.Id, ref val2);
		}
	}

	protected override void InitEntityAndSkillDt()
	{
		KscUtil.LoadDt<FKSCEntityTableRow>((UObject?)(object)KscEnv.Instance.KscWorld, GetModel().GetEntityDtPath(), GetModel().EntityDataDt);
	}

	private void InitAttrBounds()
	{
		TMap<EKSC_AttrType, EKSC_AttrType> attributeIdsWithMax = KscEnv.Instance.KscWorld.AttributeIdsWithMax;
		attributeIdsWithMax.Add((EKSC_AttrType)3, (EKSC_AttrType)2);
		attributeIdsWithMax.Add((EKSC_AttrType)13, (EKSC_AttrType)2);
		attributeIdsWithMax.Add((EKSC_AttrType)4, (EKSC_AttrType)50);
		attributeIdsWithMax.Add((EKSC_AttrType)70, (EKSC_AttrType)71);
		attributeIdsWithMax.Add((EKSC_AttrType)75, (EKSC_AttrType)76);
		attributeIdsWithMax.Add((EKSC_AttrType)80, (EKSC_AttrType)81);
	}

	protected override void CreateEntityFilter()
	{
		RedirectFilter = EntityRedirectFilter;
	}

	protected override EntityHandle? GetPossessedPlayerEntity()
	{
		return null;
	}

	protected override void SyncPlayerTransform()
	{
	}

	private void AddTreeListener()
	{
	}

	private void RemoveTreeListener()
	{
	}

	public override void OnPlayerEntityCreated()
	{
	}

	private void OnPlayerEntityCreatedNew(AKSC_Shape2D_Entity_Player kscPlayer, PinballFormationRolePb roleData)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UpdateTranslucentSortPriority(kscPlayer, roleData.RoleId);
		UActorComponent componentByClass = ((AActor)kscPlayer).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonAnimationComponent.StaticClass()));
		USpineSkeletonAnimationComponent val = (USpineSkeletonAnimationComponent)(object)((componentByClass is USpineSkeletonAnimationComponent) ? componentByClass : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			((UActorComponent)val).SetTickableWhenPaused(false);
		}
		TArray<UActorComponent> val2 = ((AActor)kscPlayer).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonRendererComponent.StaticClass()));
		for (int i = 0; i < val2.Num(); i++)
		{
			UActorComponent val3 = val2.Get(i);
			USpineSkeletonRendererComponent val4 = (USpineSkeletonRendererComponent)(object)((val3 is USpineSkeletonRendererComponent) ? val3 : null);
			if (val4 != null && ((UnrealObject)val4).IsValid())
			{
				((UActorComponent)val4).SetTickableWhenPaused(false);
			}
		}
	}

	private void OnTeamPlayerEntityCreated(AKSC_Shape2D_Entity_TeamPlayer kscTeamPlayer)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EKSC_AttrType, float> dictionary = new Dictionary<EKSC_AttrType, float>();
		GetModel().GetTeamAttrs(1001, dictionary);
		foreach (KeyValuePair<EKSC_AttrType, float> item in dictionary)
		{
			((AKSC_Entity)kscTeamPlayer).SetAttr(item.Key, (int)item.Value);
		}
		FeverBarController?.BindAttr(kscTeamPlayer);
	}

	protected void InitKscPlayerEntities()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShapeWorldReady || (!IsFormationTestMode && !IsFormationDataReady) || IsInitKscPlayerEntities)
		{
			return;
		}
		IsInitKscPlayerEntities = true;
		int formationLength = 3;
		List<PinballFormationRolePb> list = null;
		if (IsFormationDataReady)
		{
			list = GetModel()?.FormationData;
			if (list == null || list.Count == 0)
			{
				Log.Instance.Error((ELogModule)335, (ELogAuthor)68, "角色编队加载失败", new ReadOnlySpan<(string, object)>(("FormationData", (object)list)));
				return;
			}
			formationLength = list.Count;
		}
		KuroSimpleCombatController.Instance.AddEntityDt(GetCreatureSpawnId(), 10001, null, WorldOriginTransform.ToUeTransform(), (AKSC_Entity kscEntity) =>
		{
			AKSC_Shape2D_Entity_TeamPlayer val2 = (AKSC_Shape2D_Entity_TeamPlayer)(object)((kscEntity is AKSC_Shape2D_Entity_TeamPlayer) ? kscEntity : null);
			if (val2 != null)
			{
				OnTeamPlayerEntityCreated(val2);
				KscTeamPlayer = val2;
				EventSystem.Instance.Emit(EEventName.OnPinballEntityCreated, 10001);
			}
		});
		KscPlayerEntityIds = new int[formationLength];
		KscPlayerEntities = new AKSC_Shape2D_Entity_Player[formationLength];
		KscPlayerInitCount = 0;
		for (int num = 0; num < formationLength; num++)
		{
			int? num2 = null;
			PinballFormationRolePb val = null;
			if (IsFormationDataReady)
			{
				val = list[num];
				Nullable roleConfig = PinballBattleConfig.Instance.GetRoleConfig(val.RoleId);
				int? num3;
				if (!roleConfig.HasValue)
				{
					num3 = null;
				}
				else
				{
					PinballRoleConfig valueOrDefault = roleConfig.GetValueOrDefault();
					num3 = valueOrDefault.KscEntityId;
				}
				num2 = num3;
			}
			else
			{
				num2 = PlayerEntityKeys[num];
			}
			if (!num2.HasValue)
			{
				continue;
			}
			int creatureSpawnId = GetCreatureSpawnId();
			if (val != null)
			{
				GetModel().SetRoleId2CreatureId(val.RoleId, creatureSpawnId);
			}
			int positionIndex = num;
			PinballFormationRolePb capturedRoleData = val;
			KuroSimpleCombatController.Instance.AddEntityDt(creatureSpawnId, num2.Value, null, BornTransform.ToUeTransform(), (AKSC_Entity kscEntity) =>
			{
				AKSC_Shape2D_Entity_Player val2 = (AKSC_Shape2D_Entity_Player)(object)((kscEntity is AKSC_Shape2D_Entity_Player) ? kscEntity : null);
				if (val2 != null)
				{
					if (capturedRoleData != null)
					{
						OnPlayerEntityCreatedNew(val2, capturedRoleData);
					}
					KscPlayerEntities[positionIndex] = val2;
					KscPlayerEntityIds[positionIndex] = ((AKSC_Entity)val2).EntityId_;
					KscPlayerInitCount++;
					SetPlayerEntityActive(val2, active: false);
					Dictionary<int, PinballRoleTotalInfo> roleTotalMap = GetModel().RoleTotalMap;
					PinballFormationRolePb val3 = capturedRoleData;
					PinballRoleTotalInfo valueOrDefault2 = roleTotalMap.GetValueOrDefault((val3 != null) ? val3.RoleId : 0);
					PinballBattleSubController pinballBattleSubController = this;
					PinballFormationRolePb val4 = capturedRoleData;
					pinballBattleSubController.BindPlayerEntityTotalDelegate(val2, valueOrDefault2, (val4 != null) ? val4.RoleId : 0);
					if (KscPlayerInitCount == formationLength)
					{
						TArray<int> val5 = new TArray<int>();
						val5.AddUninitialized(KscPlayerEntityIds.Length);
						KscPlayerEntityIds.CopyTo(TArrayExtensions.AsSpan<int>(val5));
						UKSC_Shape2D_World? shapeWorld = ShapeWorld;
						if (shapeWorld != null)
						{
							shapeWorld.InitTeamPlayerEntityIds(ref val5);
						}
						EventSystem.Instance.Emit(EEventName.OnKscPlayerCreate);
						WorldUpdateOnceDelegateRef = DelegateUtils.ToManualReleaseDelegate<FOnWorldUpdateOnce>((Delegate)new Action(OnWorldUpdateOnce));
						UKSC_Shape2D_World? shapeWorld2 = ShapeWorld;
						if (shapeWorld2 != null)
						{
							shapeWorld2.AssignWorldUpdateOnce(ref WorldUpdateOnceDelegateRef);
						}
					}
				}
			});
		}
	}

	protected override void AddKscPlayerEntity()
	{
		if (IsFormationTestMode)
		{
			InitKscPlayerEntities();
		}
	}

	private void TempInitKscEntities()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		int num;
		if (instance == null)
		{
			num = 0;
		}
		else
		{
			AkiMapSource mapConfig = instance.MapConfig;
			num = mapConfig.MapId;
		}
		int mapId = num;
		IReadOnlyList<PinballEntityTest> readOnlyList = PinballBattleConfig.Instance?.GetWorldEntities(mapId);
		if (readOnlyList == null)
		{
			return;
		}
		Vector val = Vector.Create();
		Rotator val2 = Rotator.Create();
		foreach (PinballEntityTest item in readOnlyList)
		{
			PinballEntityTest current = item;
			Transform val3 = Transform.Create();
			Vector value = current.Location.Value;
			Vector value2 = current.Rotation.Value;
			val.X = (double)value.X + WorldOrigin.X;
			val.Y = (double)value.Y + WorldOrigin.Y;
			val.Z = GroundPositionZ;
			val3.SetLocation((IVector)(object)val);
			val2.Pitch = value2.X;
			val2.Yaw = value2.Y;
			val2.Roll = value2.Z;
			val3.SetRotation((IQuat)(object)val2.Quaternion((Quat)null));
			KuroSimpleCombatController.Instance.AddEntityDt(GetCreatureSpawnId(), current.KscEntityId, null, val3.ToUeTransform(), OnAddKscEntity);
		}
	}

	private void OnAddKscEntity(AKSC_Entity kscEntity)
	{
		AKSC_Shape2D_Entity_Bar val = (AKSC_Shape2D_Entity_Bar)(object)((kscEntity is AKSC_Shape2D_Entity_Bar) ? kscEntity : null);
		if (val != null)
		{
			OnAddKscBar(val);
		}
	}

	private void SetShapeWorldReady()
	{
		IsShapeWorldReady = true;
		if (EnableSpineParallelUpdate)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "spine.Renderer.EnableParallelUpdate 1", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "spine.Renderer.EnableParallelUpdate 0", (APlayerController)null);
		}
		if (EnableSpineShadow)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "ksc.Shape.SpineShadowEnable 1", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "ksc.Shape.SpineShadowEnable 0", (APlayerController)null);
		}
		InitFeverBar();
		InitLaunchDirectionController();
		InitKscPlayerEntities();
	}

	private void SetFormationDataReady()
	{
		IsFormationDataReady = true;
		InitKscPlayerEntities();
	}

	public Transform? GetEntityTransform(Vector location, Rotator rotation)
	{
		location.X += WorldOrigin.X;
		location.Y += WorldOrigin.Y;
		location.Z = GroundPositionZ;
		Transform val = Transform.Create();
		val.SetLocation((IVector)(object)location);
		val.SetRotation((IQuat)(object)rotation.Quaternion((Quat)null));
		return val;
	}

	public Transform? GetPlayerEntityTransform()
	{
		return BornTransform;
	}

	public void OnAddKscBar(AKSC_Shape2D_Entity_Bar kscBarEntity)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		PinballBattlePlayerBarController pinballBattlePlayerBarController = new PinballBattlePlayerBarController();
		pinballBattlePlayerBarController.Init(kscBarEntity, GetModel());
		if ((int)kscBarEntity.Side == 0)
		{
			KscEntityLeftBar = kscBarEntity;
			LeftBarController = pinballBattlePlayerBarController;
		}
		else
		{
			KscEntityRightBar = kscBarEntity;
			RightBarController = pinballBattlePlayerBarController;
		}
	}

	private void TempInitCamera(float? overrideFov = null)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldConfigCache = GetModel().WorldConfigCache;
		if (worldConfigCache.HasValue)
		{
			PinballWorldConfig value = worldConfigCache.Value;
			Vector value2 = value.CameraLocation.Value;
			Vector value3 = value.CameraRotation.Value;
			Vector val = Vector.Create();
			val.X = WorldOrigin.X + (double)value2.X;
			val.Y = WorldOrigin.Y + (double)value2.Y;
			val.Z = WorldOrigin.Z + (double)value2.Z;
			Rotator rotation = Rotator.Create(value3.X, value3.Y, value3.Z);
			EnterFixCamera(val, rotation, BaseFov = overrideFov ?? ((float)value.CameraFov));
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		Net.Instance.Register((ENotifyMessageId)28143, (Action<IMessage, CallbackStatus>)OnPinballStartNotify);
		Net.Instance.Register((ENotifyMessageId)20823, (Action<IMessage, CallbackStatus>)OnPinballGameStateChangeNotify);
		Net.Instance.Register((ENotifyMessageId)24220, (Action<IMessage, CallbackStatus>)OnPinballSettleNotify);
		Net.Instance.Register((ENotifyMessageId)20810, (Action<IMessage, CallbackStatus>)OnPinballInGameStarChangeNotify);
		Net.Instance.Register((ENotifyMessageId)18137, (Action<IMessage, CallbackStatus>)OnPinballUpdateWaveNotify);
		Net.Instance.Register((ENotifyMessageId)28847, (Action<IMessage, CallbackStatus>)OnPinballSpawnFinishNotify);
		GetModel().FirstWaveMonsterTracker.OnAllSpawned = () =>
		{
			FirstStartLaunch();
		};
		GetModel().CurWaveMachineTracker.OnAllSpawned = () =>
		{
			OnAllCurWaveMachineSpawned();
		};
	}

	protected override void OnClear()
	{
		base.OnClear();
		Net.Instance.UnRegister((ENotifyMessageId)28143);
		Net.Instance.UnRegister((ENotifyMessageId)20823);
		Net.Instance.UnRegister((ENotifyMessageId)24220);
		Net.Instance.UnRegister((ENotifyMessageId)20810);
		Net.Instance.UnRegister((ENotifyMessageId)18137);
		Net.Instance.UnRegister((ENotifyMessageId)28847);
		GetModel().FirstWaveMonsterTracker.OnAllSpawned = null;
		GetModel().CurWaveMachineTracker.OnAllSpawned = null;
	}

	private void OnPinballSpawnFinishNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((PinballSpawnFirstFinishNotify)msg).WaveId == 1)
		{
			GetModel().FirstWaveMonsterTracker.MarkServerDone();
		}
	}

	private void OnPinballStartNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PinballStartNotify val = (PinballStartNotify)msg;
		if (val.InProgressPb != null)
		{
			GetModel().PreloadFormationData = new List<PinballFormationRolePb>((IEnumerable<PinballFormationRolePb>)val.InProgressPb.PinballFormation);
			PinballModel.Instance.CurLevelConfigId = val.InProgressPb.LevelId;
		}
		if (val.RealLevelId != 0)
		{
			PinballModel.Instance.CurLevelId = val.RealLevelId;
		}
	}

	private void OnPinballUpdateWaveNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int waveId = ((PinballUpdateWaveNotify)msg).WaveId;
		GetModel().CurWave = waveId;
		GetModel().CurWaveMachineTracker.MarkServerDone();
	}

	private void OnPinballInGameStarChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> starInfo = ((PinballInGameStarChangeNotify)msg).StarInfo;
		PinballBattleSubModel model = GetModel();
		for (int i = 0; i < starInfo.Count; i++)
		{
			model.StarInfo[i] = starInfo[i];
		}
	}

	private void OnPinballGameStateChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Invalid comparison between Unknown and I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		PinballInGameStateChangeNotify val = (PinballInGameStateChangeNotify)msg;
		PinballInGameStatePb inGameState = val.InGameState;
		PinballBattleSubModel model = GetModel();
		model.GameState = (int)inGameState;
		if ((int)inGameState == 1)
		{
			PinballInProgressPb inProgressPb = val.InProgressPb;
			model.LevelId = inProgressPb.LevelId;
			model.UsedReviveTime = inProgressPb.ReviveTimesCost;
			model.MaxReviveTime = inProgressPb.MaxReviveTimes;
			model.SetFormationData(new List<PinballFormationRolePb>((IEnumerable<PinballFormationRolePb>)inProgressPb.PinballFormation));
			model.MonsterAttrRate[(EKSC_AttrType)7] = (float)inProgressPb.MonsterAttrRate[0] * 0.0001f;
			model.MonsterAttrRate[(EKSC_AttrType)10] = (float)inProgressPb.MonsterAttrRate[1] * 0.0001f;
			model.MonsterAttrRate[(EKSC_AttrType)3] = (float)inProgressPb.MonsterAttrRate[2] * 0.0001f;
			model.TeamBuffList = new List<int>((IEnumerable<int>)inProgressPb.AllyKscBuffIds);
			SetFormationDataReady();
		}
		else if ((int)inGameState == 2)
		{
			PinballSettlePreSubmitPb settlePreSubmitPb = val.SettlePreSubmitPb;
			model.UsedReviveTime = settlePreSubmitPb.ReviveTimesCost;
			model.MaxReviveTime = settlePreSubmitPb.MaxReviveTimes;
		}
		if ((int)inGameState == 1)
		{
			StartScheduledSyncData();
		}
		else
		{
			StopAllTimerTask();
		}
		HandleGameStateChangeReason(val.ChangeReason);
	}

	private void HandleGameStateChangeReason(PinballStateChangeReasonPb reason)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		PinballController instance = PinballController.Instance;
		switch ((int)reason)
		{
		case 0:
			RequestSettle();
			return;
		case 1:
		{
			PinballBattleRevivePopupViewParam param = new PinballBattleRevivePopupViewParam
			{
				ConfirmCallback = () =>
				{
					RequestTeamRevive();
				},
				CancelCallback = () =>
				{
					RequestSettle();
				}
			};
			UiManager.Instance.OpenView(EUiViewName.PinballRevivePopupView, param);
			return;
		}
		case 2:
			RequestSettle();
			return;
		case 3:
			RequestSettle();
			return;
		}
		if ((int)reason != 10)
		{
			if ((int)reason == 11)
			{
				UKSC_Shape2D_World? shapeWorld = ShapeWorld;
				if (shapeWorld != null)
				{
					shapeWorld.ReviveTeam();
				}
				NeedSendLaunchRequest = true;
			}
		}
		else
		{
			instance?.ShowLevelStartTips(GetModel().CurWave, GetModel().GetMaxWave());
		}
	}

	public void FirstStartLaunch()
	{
		ReadyLaunch();
		NeedSendLaunchRequest = true;
		IsFirstLaunch = true;
		StartAutoLaunchTimer();
	}

	private void OnPinballSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		PinballSettleNotify notify = (PinballSettleNotify)msg;
		UniTaskExtensions.Forget(OnPinballSettleAsync(notify));
	}

	[AsyncStateMachine(typeof(_003COnPinballSettleAsync_003Ed__140))]
	private UniTask OnPinballSettleAsync(PinballSettleNotify notify)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnPinballSettleAsync_003Ed__140 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.notify = notify;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPinballSettleAsync_003Ed__140>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.PinballBattlePauseView))
		{
			CustomPromise? canOpenSettleResultPromise = CanOpenSettleResultPromise;
			if (canOpenSettleResultPromise != null)
			{
				canOpenSettleResultPromise.SetResult();
			}
		}
	}

	[AsyncStateMachine(typeof(_003COpenSettleViewAsync_003Ed__142))]
	private UniTask OpenSettleViewAsync(bool isWin, Action openSettleView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSettleViewAsync_003Ed__142 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isWin = isWin;
		obj.openSettleView = openSettleView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSettleViewAsync_003Ed__142>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestGameDataSync()
	{
		if (Time.Instance.Now - LastSyncRealTimeMs < 5000.0)
		{
			return;
		}
		LastSyncRealTimeMs = Time.Instance.Now;
		PinballInGameSyncPayloadRequest val = PinballInGameSyncPayloadRequest.Create();
		val.Payload = GetModel().GetPayloadData();
		Net.Instance.Call((ERequestMessageId)22477, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			PinballInGameSyncPayloadResponse val2 = (PinballInGameSyncPayloadResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("errorCode", val2.ErrorCode);
				buffer[1] = ("messageId", 22966);
				instance.Warn((ELogModule)335, (ELogAuthor)91, "战斗数据定时同步返回错误", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	private void StartScheduledSyncData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (PayloadSyncTimerHandle == null)
		{
			PayloadSyncTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				RequestGameDataSync();
			}), 10000f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void StopScheduledSyncData()
	{
		if (PayloadSyncTimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(PayloadSyncTimerHandle);
			PayloadSyncTimerHandle = null;
		}
	}

	private void StopAllTimerTask()
	{
		StopScheduledSyncData();
		StopAutoLaunchTimer();
	}

	public void RequestTeamAllDie()
	{
		PinballTeamDieRequest val = PinballTeamDieRequest.Create();
		Net.Instance.Call((ERequestMessageId)26185, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PinballTeamDieResponse val2 = (PinballTeamDieResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19311);
			}
		}), 0);
	}

	public void RequestTeamRevive()
	{
		PinballTeamReviveRequest val = PinballTeamReviveRequest.Create();
		Net.Instance.Call((ERequestMessageId)24066, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PinballTeamReviveResponse val2 = (PinballTeamReviveResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23035);
			}
		}), 0);
	}

	public void RequestQuit()
	{
		StopAllTimerTask();
		PinballQuitRequest val = PinballQuitRequest.Create();
		val.Payload = GetModel().GetPayloadData();
		val.NeedNotify = true;
		Net.Instance.Call((ERequestMessageId)19357, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PinballQuitResponse val2 = (PinballQuitResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 22483);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRestart_003Ed__150))]
	public UniTask Restart(List<int>? roleIdList = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRestart_003Ed__150 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestart_003Ed__150>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestBonusFullWin()
	{
		StopAllTimerTask();
		PinballBonusFullWinRequest val = PinballBonusFullWinRequest.Create();
		val.Payload = GetModel().GetPayloadData();
		Net.Instance.Call((ERequestMessageId)18973, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PinballBonusFullWinResponse val2 = (PinballBonusFullWinResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 23674);
			}
		}), 0);
	}

	public void RequestSettle()
	{
		StopAllTimerTask();
		PinballSetPayloadRequest val = PinballSetPayloadRequest.Create();
		val.Payload = GetModel().GetPayloadData();
		Net.Instance.Call((ERequestMessageId)19434, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PinballSetPayloadResponse val2 = (PinballSetPayloadResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27649);
			}
		}), 0);
	}

	private void OnBlackFadeScreenFinish()
	{
		CustomPromise? canRequestSettlePromise = CanRequestSettlePromise;
		if (canRequestSettlePromise != null)
		{
			canRequestSettlePromise.SetResult();
		}
	}

	private void RequestLaunch()
	{
		PinballInGameKickBallRequest val = PinballInGameKickBallRequest.Create();
		Net.Instance.Call((ERequestMessageId)24538, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			PinballInGameKickBallResponse val2 = (PinballInGameKickBallResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22193);
			}
		}), 0);
	}

	private void OnScoreChanged(int score)
	{
		if (!AlreadyRequestBonusWin && GetModel().CheckBonusFullWin())
		{
			AlreadyRequestBonusWin = true;
			RequestBonusFullWin();
		}
	}

	public static void RequestEnterInst(int levelId, List<int> roleIdList)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		PinballCtx val = PinballCtx.Create();
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
		if (!pinballLevelConfigById.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)91, (UObject?)(object)KscEnv.Instance.KscWorld, "[星弹奇游]副本进入请求异常：关卡配置为空", ("levelId", (object)levelId));
			return;
		}
		foreach (int roleId in roleIdList)
		{
			if (!PinballConfig.Instance.GetPinballRoleConfigById(roleId).HasValue)
			{
				KscLog.Error(KscLog.EModule.Common, (ELogAuthor)91, (UObject?)(object)KscEnv.Instance.KscWorld, "[星弹奇游]副本进入请求异常：角色配置为空", ("roleId", (object)roleId));
				return;
			}
		}
		val.LevelId = levelId;
		foreach (int roleId2 in roleIdList)
		{
			val.FormationRoles.Add(roleId2);
		}
		InstanceDungeonModel.Instance.InstanceEnterContentText.PinballCtx = val;
		PinballLevelConfig value = pinballLevelConfigById.Value;
		int instId = value.InstId;
		value = pinballLevelConfigById.Value;
		if (value.Type == 4)
		{
			int dailyRandomLevelId = PinballModel.Instance.ActivityData.GetDailyRandomLevelId();
			if (dailyRandomLevelId > 0)
			{
				value = PinballConfig.Instance.GetPinballLevelConfigById(dailyRandomLevelId).Value;
				instId = value.InstId;
			}
		}
		UniTaskExtensions.Forget<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(instId, new List<int>()));
	}

	protected override void OnHandleHeadHpInfo(FKSC_HeadHpContext headInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)headInfo.HeadUiType == 4;
		bool flag2 = (int)headInfo.HeadUiType == 6;
		if (!flag && !flag2)
		{
			Log.Instance.Warn((ELogModule)335, (ELogAuthor)91, $"未处理的KSC头部UI数据！EKSC_HeadUiType = {headInfo.HeadUiType}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (flag)
		{
			EventSystem.Instance.Emit<FKSC_HeadHpContext>(EEventName.OnPinballEntityHpChanged, headInfo);
		}
		if (flag2)
		{
			GetModel().PinballBattleHeadStateManager?.UpdateHeadState(headInfo);
		}
	}

	protected override void OnHandlePlayerHeadHpInfo(KscHeadStateData kscPlayerHeadStateData, FKSC_HeadHpContext headInfo)
	{
		base.OnHandlePlayerHeadHpInfo(kscPlayerHeadStateData, headInfo);
		PlayerHpHandle.OnPlayerHpChange(kscPlayerHeadStateData);
		OnHandleHeadHpInfo(headInfo);
	}

	[AsyncStateMachine(typeof(_003CLoadHeadStateCurve_003Ed__159))]
	protected override UniTask LoadHeadStateCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadHeadStateCurve_003Ed__159 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadHeadStateCurve_003Ed__159>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadHeadStateDynamicBatchActor_003Ed__160))]
	protected override UniTask LoadHeadStateDynamicBatchActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadHeadStateDynamicBatchActor_003Ed__160 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadHeadStateDynamicBatchActor_003Ed__160>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadHeadStateViewActor_003Ed__161))]
	protected override UniTask LoadHeadStateViewActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadHeadStateViewActor_003Ed__161 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadHeadStateViewActor_003Ed__161>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnInputTriggerBar()
	{
		PinballBattleLaunchPhaseController? launchPhaseController = LaunchPhaseController;
		if (launchPhaseController != null && launchPhaseController.IsActive())
		{
			LaunchBall();
			return;
		}
		AKSC_Shape2D_Entity_Bar? kscEntityLeftBar = KscEntityLeftBar;
		if (kscEntityLeftBar != null)
		{
			kscEntityLeftBar.TriggerBar();
		}
		AKSC_Shape2D_Entity_Bar? kscEntityRightBar = KscEntityRightBar;
		if (kscEntityRightBar != null)
		{
			kscEntityRightBar.TriggerBar();
		}
	}

	public void OnInputRebuildBounds()
	{
		UKSC_DA_Shape2D_WorldBounds shapeWorldBoundsDa = GetModel().ShapeWorldBoundsDa;
		if (shapeWorldBoundsDa != null)
		{
			UKSC_Shape2D_World? shapeWorld = ShapeWorld;
			if (shapeWorld != null)
			{
				shapeWorld.RebuildWorldBounds((UKSC_DA_WorldBounds)(object)shapeWorldBoundsDa);
			}
		}
	}

	public void OnInputResetPlayerPosition()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UKSC_Shape2D_World? shapeWorld = ShapeWorld;
		AKSC_Shape2D_Entity_Player val = ((shapeWorld != null) ? shapeWorld.TeamPlayerEntities.Get(0) : null);
		if (val != null)
		{
			FTransform val2 = BornTransform.ToUeTransformOld();
			val.SetEntityTransformDebug(ref val2);
		}
	}

	public bool OnInputUseSkill(int roleIndex, int skillIndex = 0)
	{
		if (roleIndex < KscPlayerEntities.Length)
		{
			AKSC_Shape2D_Entity_Player val = KscPlayerEntities[roleIndex];
			if (val != null && val.IsPlayerAlive)
			{
				val.UseSkill(skillIndex);
				EventSystem.Instance.Emit(EEventName.OnPinballRoleUseSkill, GetModel().GetRoleIdByEntityId(((AKSC_Entity)val).EntityId_).GetValueOrDefault());
				return true;
			}
		}
		return false;
	}

	public void OnInputUseTeamSkill(int skillIndex)
	{
		if (KscTeamPlayer != null)
		{
			KscTeamPlayer.UseSkill(skillIndex, true);
		}
	}

	protected int GetCreatureSpawnId()
	{
		CreatureIdCounter++;
		return CreatureIdCounter;
	}

	private void OnKscEntitySummon(FTransformDouble ueOwnerTransform, in TArray<FKSC_SpawnEntity> contexts, int summonerEntityId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		int num = contexts.Num();
		for (int i = 0; i < num; i++)
		{
			FKSC_SpawnEntity val = contexts.Get(i);
			FTransformDouble transform;
			if (val.IsUseAbsoluteTrans)
			{
				FTransformDouble entityTrans = val.EntityTrans;
				FTransformDouble val2 = WorldOriginTransform.ToUeTransform();
				transform = UKismetMathLibrary.D_ComposeTransforms(ref entityTrans, ref val2);
			}
			else
			{
				FTransformDouble entityTrans = val.EntityTrans;
				transform = UKismetMathLibrary.D_ComposeTransforms(ref entityTrans, ref ueOwnerTransform);
			}
			SpawnEntityById(GetCreatureSpawnId(), val.EntityId, transform, summonerEntityId);
		}
	}

	private void OnRelaunchPlayer()
	{
		ReadyLaunch();
	}

	private void OnTeamAllDead()
	{
		RequestTeamAllDie();
	}

	private void OnWorldUpdateOnce()
	{
		List<PinballFormationRolePb> list = GetModel().FormationData ?? new List<PinballFormationRolePb>();
		for (int i = 0; i < KscPlayerEntities.Length; i++)
		{
			AKSC_Shape2D_Entity_Player kscPlayer = KscPlayerEntities[i];
			PinballFormationRolePb val = ((list.Count > i) ? list[i] : null);
			if (val != null)
			{
				InitPlayerEntityAttrAndBuffs(kscPlayer, val);
			}
		}
		if (WorldUpdateOnceDelegateRef != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnWorldUpdateOnce));
			WorldUpdateOnceDelegateRef = null;
		}
	}

	private void InitPlayerEntityAttrAndBuffs(AKSC_Shape2D_Entity_Player kscPlayer, PinballFormationRolePb roleData)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		PinballBattleSubModel model = GetModel();
		TMap<EKSC_AttrType, int> attrs_ = ((AKSC_Entity)kscPlayer).GetSkillComp().AttrSet_.Attrs_;
		Dictionary<EKSC_AttrType, int> defaultAttrs = model.GetDefaultAttrs(attrs_);
		HashSet<int> valueOrDefault = model.RoleBornBuffsMap.GetValueOrDefault(roleData.RoleId);
		if (valueOrDefault != null)
		{
			foreach (int item in valueOrDefault)
			{
				if (model.LoadedBuffDaMap.TryGetValue(item, out UKSC_DA_Buff value))
				{
					((AKSC_Entity)kscPlayer).ApplyBuffSelf(value);
				}
			}
		}
		List<int> teamBuffList = model.TeamBuffList;
		if (teamBuffList != null)
		{
			foreach (int item2 in teamBuffList)
			{
				if (model.LoadedBuffDaMap.TryGetValue(item2, out UKSC_DA_Buff value2))
				{
					((AKSC_Entity)kscPlayer).ApplyBuffSelf(value2);
				}
			}
		}
		Dictionary<EKSC_AttrType, float> dictionary = new Dictionary<EKSC_AttrType, float>();
		GetModel().GetRoleBornAttrs(roleData, dictionary);
		Enumerator<EKSC_AttrType, int> enumerator3 = attrs_.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				var (key, num2) = enumerator3.Current;
				int valueOrDefault2 = defaultAttrs.GetValueOrDefault(key, 0);
				int num3 = num2 - valueOrDefault2;
				if (num3 != 0)
				{
					dictionary[key] = dictionary.GetValueOrDefault(key, 0f) + (float)num3;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		float valueOrDefault3 = dictionary.GetValueOrDefault((EKSC_AttrType)2, 0f);
		if (valueOrDefault3 > 0f)
		{
			float valueOrDefault4 = dictionary.GetValueOrDefault((EKSC_AttrType)52, 0f);
			float valueOrDefault5 = dictionary.GetValueOrDefault((EKSC_AttrType)56, 0f);
			valueOrDefault3 = (dictionary[(EKSC_AttrType)3] = (dictionary[(EKSC_AttrType)2] = (float)Math.Ceiling(valueOrDefault3 * (1f + valueOrDefault4 * 0.0001f) + valueOrDefault5)));
			dictionary[(EKSC_AttrType)13] = valueOrDefault3;
		}
		foreach (KeyValuePair<EKSC_AttrType, float> item3 in dictionary)
		{
			((AKSC_Entity)kscPlayer).SetAttr(item3.Key, (int)item3.Value);
		}
		GetModel().SetRoleBaseAttrsRecord(roleData, dictionary);
	}

	protected bool SpawnEntityById(int creatureId, int configId, FTransformDouble transform, int? summonerEntityId = null)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		Nullable creatureConfig = PinballBattleConfig.Instance.GetCreatureConfigById(configId);
		if (!creatureConfig.HasValue)
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)68, (UObject?)(object)KscEnv.Instance.KscWorld, "[弹球玩法]实体配置不存在", ("creatureConfig", (object)creatureConfig));
			return false;
		}
		PinballCreature value = creatureConfig.Value;
		int kscEntityId = value.KscEntityId;
		string entityPathById = KuroSimpleCombatController.Instance.CurSubModel.GetEntityPathById(kscEntityId);
		if (string.IsNullOrEmpty(entityPathById))
		{
			KscLog.Error(KscLog.EModule.Common, (ELogAuthor)68, (UObject?)(object)KscEnv.Instance.KscWorld, "[弹球玩法]实体资产路径不存在", ("simpleCombatId", (object)kscEntityId));
			return false;
		}
		Dictionary<int, int> dictionary = null;
		if (summonerEntityId.HasValue)
		{
			value = creatureConfig.Value;
			if (value.SummonLifeInherit > 0)
			{
				AKSC_Entity? obj = ((!GetModel().KscEntities.TryGetValue(summonerEntityId.Value, out KscEntityHandle value2)) ? null : value2?.KscEntity);
				object obj2;
				if (obj == null)
				{
					obj2 = null;
				}
				else
				{
					UKSC_SkillComp skillComp = obj.GetSkillComp();
					if (skillComp == null)
					{
						obj2 = null;
					}
					else
					{
						UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
						obj2 = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
					}
				}
				TMap<EKSC_AttrType, int> val = (TMap<EKSC_AttrType, int>)obj2;
				if (val != null)
				{
					dictionary = new Dictionary<int, int>();
					int valueOrDefault = ((IReadOnlyDictionary<EKSC_AttrType, int>)val).GetValueOrDefault((EKSC_AttrType)2, 0);
					value = creatureConfig.Value;
					float num = (float)value.SummonLifeInherit * 0.0001f;
					float num2 = (float)Math.Ceiling((float)valueOrDefault * num);
					if (num2 > 0f)
					{
						dictionary[2] = (int)num2;
						dictionary[3] = (int)num2;
						dictionary[13] = (int)num2;
					}
				}
			}
		}
		KuroSimpleCombatController instance = KuroSimpleCombatController.Instance;
		KscEntityParam kscEntityParam = new KscEntityParam
		{
			CreatureId = creatureId,
			SimpleCombatId = kscEntityId,
			AssetPath = entityPathById
		};
		value = creatureConfig.Value;
		kscEntityParam.PropertyId = value.AttrId;
		kscEntityParam.Transform = transform;
		value = creatureConfig.Value;
		kscEntityParam.Buffs = KscUtil.ToBuffParam(value.GetBornBuffArray());
		kscEntityParam.AttributeMap = dictionary;
		kscEntityParam.FinishCallback = (AKSC_Entity kscEntity) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if (summonerEntityId.HasValue)
			{
				PinballCreature value3 = creatureConfig.Value;
				if (value3.SummonBuffId != 0)
				{
					Dictionary<int, UKSC_DA_Buff> loadedBuffDaMap = GetModel().LoadedBuffDaMap;
					value3 = creatureConfig.Value;
					if (loadedBuffDaMap.TryGetValue(value3.SummonBuffId, out UKSC_DA_Buff value4))
					{
						kscEntity.ApplyBuffByOther(value4, summonerEntityId.Value);
					}
				}
			}
			SetSpineCompTickEnabled(kscEntity, enabled: true);
		};
		instance.AsyncAddEntity(kscEntityParam);
		return true;
	}

	private void RefreshCameraFov()
	{
		SceneCamera? sceneCamera = CameraController.Instance.MainModel.SceneCamera;
		object obj;
		if (sceneCamera == null)
		{
			obj = null;
		}
		else
		{
			SceneCameraDisplayComponent? displayComponent = sceneCamera.DisplayComponent;
			if (displayComponent == null)
			{
				obj = null;
			}
			else
			{
				SceneSubCamera? curSceneSubCamera = displayComponent.CurSceneSubCamera;
				if (curSceneSubCamera == null)
				{
					obj = null;
				}
				else
				{
					BP_CineCamera_C? camera = curSceneSubCamera.Camera;
					obj = ((camera != null) ? ((ACineCameraActor)camera).GetCineCameraComponent() : null);
				}
			}
		}
		UCineCameraComponent val = (UCineCameraComponent)obj;
		if (val != null)
		{
			float fieldOfView = AdjustCameraFovByScreenHeight(BaseFov);
			((UCameraComponent)val).SetFieldOfView(fieldOfView);
		}
	}

	public float AdjustCameraFovByScreenHeight(float baseFov)
	{
		TsCharacterController characterController = Global.CharacterController;
		if (characterController != null)
		{
			int num = 0;
			int num2 = 0;
			((APlayerController)characterController).GetViewportSize(ref num, ref num2);
			float num3 = (float)num / (float)num2;
			float num4 = MathCommon.DegreeToRadian(baseFov);
			float val = MathCommon.RadianToDegree(2f * (float)Math.Atan((double)(1.7777778f / num3) * Math.Tan(num4 / 2f)));
			return Math.Max(baseFov, val);
		}
		return baseFov;
	}

	private void InitBackgroundMaterial()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClassWithTag((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(AStaticMeshActor.StaticClass()), FNameUtil.GetDynamicFName("Background").Value, ref val);
		if (val.Num() == 0)
		{
			return;
		}
		AActor val2 = val.Get(0);
		AActor obj = ((val2 is AStaticMeshActor) ? val2 : null);
		UStaticMeshComponent val3 = ((obj != null) ? ((AStaticMeshActor)obj).StaticMeshComponent : null);
		UMaterialInterface val4 = ((val3 != null) ? ((UPrimitiveComponent)val3).GetMaterial(0) : null);
		BgDynamicMat = ((val3 != null) ? ((UPrimitiveComponent)val3).CreateDynamicMaterialInstance(0, val4, default(FName)) : null);
		int curLevelId = PinballModel.Instance.CurLevelId;
		if (curLevelId != 0)
		{
			Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(curLevelId);
			if (pinballLevelConfigById.HasValue)
			{
				PinballLevelConfig value = pinballLevelConfigById.Value;
				ChangeBackground(value.LevelBg);
			}
		}
	}

	private void ChangeBackground(string texturePath)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(texturePath))
		{
			UTexture val = ResourceSystem.Instance.Load<UTexture>(texturePath, "js_undefined");
			UMaterialInstanceDynamic? bgDynamicMat = BgDynamicMat;
			if (bgDynamicMat != null)
			{
				bgDynamicMat.SetTextureParameterValue(FNameUtil.GetDynamicFName("Background").Value, val);
			}
		}
	}

	private void UpdateCombo()
	{
		if (ShapeWorld != null)
		{
			int worldAttr = ((UKSC_World)ShapeWorld).GetWorldAttr((EKSC_WorldAttrType)7);
			GetModel()?.SetCombo(worldAttr);
		}
	}

	private void UpdateDamageInfo()
	{
		if (ShapeWorld != null)
		{
			if (DamageInfo == null)
			{
				DamageInfo = new TMap<int, int>();
			}
			ShapeWorld.GetDamageInfo(ref DamageInfo);
			GetModel().UpdateDamageInfo(DamageInfo);
		}
	}

	public void CreateLaunchController()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create((IVector)(object)WorldOrigin);
		val.Z = GroundPositionZ;
		Nullable val2 = GetModel()?.WorldConfigCache;
		if (val2.HasValue)
		{
			double y = val.Y;
			PinballWorldConfig value = val2.Value;
			val.Y = y + (double)value.LaunchSplineYOffset;
		}
		LaunchBallItem?.Show();
		AActor rootActor = LaunchBallItem.GetRootActor();
		FHitResult val3 = new FHitResult();
		rootActor.D_K2_SetActorLocation(val.ToUeVector(false), false, ref val3, false);
		LaunchPhaseController = new PinballBattleLaunchPhaseController();
		LaunchPhaseController.SetupSplineMotion(rootActor, 319850000, LaunchSpeedCurve, LaunchDegCurve);
	}

	public void ReadyLaunch()
	{
		SetAllPlayerEntityActive(active: false);
		LaunchPhaseController?.StartSplineMotion();
	}

	public void LaunchBall()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		PinballBattleLaunchPhaseController? launchPhaseController = LaunchPhaseController;
		if (launchPhaseController == null || !launchPhaseController.IsActive())
		{
			return;
		}
		UKSC_Shape2D_World? shapeWorld = ShapeWorld;
		AKSC_Shape2D_Entity_Player val = ((shapeWorld != null) ? shapeWorld.TeamPlayerEntities.Get(0) : null);
		if (val == null)
		{
			return;
		}
		SetAllPlayerEntityActive(active: true);
		FVector value = LaunchPhaseController.GetCurrentActorPosition().Value;
		float currentAngle = LaunchPhaseController.GetCurrentAngle();
		UKSC_DA_Shape2D_World? shapeWorldDa = GetModel().ShapeWorldDa;
		float num = ((shapeWorldDa != null) ? shapeWorldDa.LaunchSpeed : 0f);
		UKSC_Move moveComponent = ((AKSC_Entity)val).GetMoveComponent();
		UKSC_Shape2DMove val2 = (UKSC_Shape2DMove)(object)((moveComponent is UKSC_Shape2DMove) ? moveComponent : null);
		Transform val3 = Transform.Create();
		val3.SetLocation((IVector)(object)value);
		AKSC_Shape2D_Entity_Player[] kscPlayerEntities = KscPlayerEntities;
		foreach (AKSC_Shape2D_Entity_Player val4 in kscPlayerEntities)
		{
			if (val4 != null && val4.IsPlayerAlive)
			{
				FTransformDouble val5 = val3.ToUeTransform();
				((AKSC_Entity)val4).SetTransformByWorld(ref val5);
			}
		}
		FVector2D val6 = new FVector2D(0f, 1f);
		FVector2D rotated = val6.GetRotated(currentAngle);
		if (val2 != null)
		{
			val2.Launch(num, rotated, false, false);
		}
		LaunchPhaseController.StopSplineMotion();
		if (NeedSendLaunchRequest)
		{
			NeedSendLaunchRequest = false;
			RequestLaunch();
		}
		if (IsFirstLaunch)
		{
			EventSystem.Instance.Emit(EEventName.OnPinballFirstLaunch);
		}
		IsFirstLaunch = false;
		StopAutoLaunchTimer();
	}

	public void SetAllPlayerEntityActive(bool active, bool checkIsAlive = true)
	{
		AKSC_Shape2D_Entity_Player[] kscPlayerEntities = KscPlayerEntities;
		foreach (AKSC_Shape2D_Entity_Player val in kscPlayerEntities)
		{
			if (val != null)
			{
				SetPlayerEntityActive(val, active, checkIsAlive);
			}
		}
	}

	public void SetPlayerEntityActive(AKSC_Shape2D_Entity_Player entity, bool active, bool checkIsAlive = true)
	{
		if (!checkIsAlive || entity.IsPlayerAlive)
		{
			((AKSC_Entity)entity).SetEntityActive(active);
			((AActor)entity).SetActorHiddenInGame(!active);
			if (!active)
			{
				((AKSC_Entity)entity).SetLocationByWorld(ref EntityHidePosition);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadCurveAsync_003Ed__187))]
	private UniTask<UCurveFloat?> LoadCurveAsync(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveAsync_003Ed__187 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveAsync_003Ed__187>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitFeverBar()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Transform val = Transform.Create((ITransform)(object)WorldOriginTransform.ToUeTransform());
		Nullable worldConfigCache = GetModel().WorldConfigCache;
		float dissolveMin = 0f;
		float dissolveMax = 1f;
		if (worldConfigCache.HasValue)
		{
			Vector location = val.GetLocation();
			double y = location.Y;
			PinballWorldConfig value = worldConfigCache.Value;
			location.Y = y + (double)value.FeverBarYOffset;
			val.SetLocation((IVector)(object)location);
			value = worldConfigCache.Value;
			if (value.FeverBarDissolveRangeLength > 1)
			{
				value = worldConfigCache.Value;
				dissolveMin = value.FeverBarDissolveRange(0);
				value = worldConfigCache.Value;
				dissolveMax = value.FeverBarDissolveRange(1);
			}
		}
		FeverBar = ActorSystem.Instance.Spawn<BP_Fever_Bar_C>(BP_Fever_Bar_C.StaticClass(), val.ToUeTransform(), (AActor)null);
		FeverBarController = new PinballBattleFeverBarController();
		FeverBarController.Init(FeverBar, dissolveMin, dissolveMax, FeverBarMaterial);
	}

	private void InitLaunchDirectionController()
	{
		if (LaunchDirectionItem != null)
		{
			LaunchDirectionController = new PinballBattleLaunchDirectionController();
			LaunchDirectionController.Init(LaunchDirectionItem);
		}
	}

	public void BindBossSkillStateChangeDelegate(AKSC_Shape2D_Entity kscEntity)
	{
		ClearBossSkillStateChangeDelegate();
		BossSkillStateChangeDelegate = DelegateUtils.ToManualReleaseDelegate<FOnShape2DSkillStateChange>((Delegate)new Action<int, EKSC_Skill_State>(OnBossSkillStateChange));
		kscEntity.AssignSkillStateChange(ref BossSkillStateChangeDelegate);
	}

	public void ClearBossSkillStateChangeDelegate()
	{
		if (BossSkillStateChangeDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int, EKSC_Skill_State>(OnBossSkillStateChange));
			BossSkillStateChangeDelegate = null;
		}
	}

	private void ClearTotalDelegateList()
	{
		foreach (Delegate roleSkillDelegate in RoleSkillDelegateList)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(roleSkillDelegate);
		}
		foreach (Delegate playerStateChangeDelegate in PlayerStateChangeDelegateList)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(playerStateChangeDelegate);
		}
		RoleSkillDelegateList.Clear();
		PlayerStateChangeDelegateList.Clear();
		ClearBossSkillStateChangeDelegate();
	}

	private void BindPlayerEntityTotalDelegate(AKSC_Shape2D_Entity_Player playerEntity, IPinballRoleTotalInfo roleTotalData, int roleId)
	{
		Action<int, EKSC_Skill_State> action = (int skillIndex, EKSC_Skill_State state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				switch (skillIndex)
				{
				case 1:
					GetModel().DashTimes++;
					break;
				case 0:
					roleTotalData.SkillTimes++;
					break;
				}
			}
		};
		FOnShape2DSkillStateChange val = DelegateUtils.ToManualReleaseDelegate<FOnShape2DSkillStateChange>((Delegate)action);
		RoleSkillDelegateList.Add(action);
		((AKSC_Shape2D_Entity)playerEntity).AssignSkillStateChange(ref val);
		Action<bool> action2 = (bool isAlive) =>
		{
			EventSystem.Instance.Emit(EEventName.OnPinballRoleStateChange, GetModel().GetRoleIdByEntityId(((AKSC_Entity)playerEntity).EntityId_).GetValueOrDefault(), isAlive);
			if (isAlive)
			{
				roleTotalData.ReviveTimes++;
				UpdateTranslucentSortPriority(playerEntity, roleId);
			}
			else
			{
				roleTotalData.DieTimes++;
				UpdateTranslucentSortPriority(playerEntity, roleId, 1);
			}
		};
		FOnPlayerStateChange val2 = DelegateUtils.ToManualReleaseDelegate<FOnPlayerStateChange>((Delegate)action2);
		PlayerStateChangeDelegateList.Add(action2);
		playerEntity.AssignPlayerStateChange(ref val2);
	}

	public void OnBossSkillStateChange(int skillIndex, EKSC_Skill_State state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			GetModel().BossSkillTimes++;
		}
	}

	private void UpdateDamageTotalInfo()
	{
		if (ShapeWorld != null)
		{
			if (DamageTotalInfo == null)
			{
				DamageTotalInfo = new TArray<FKSC_Shape2D_DamageTotalInfo>();
			}
			ShapeWorld.GetDamageTotalInfo(ref DamageTotalInfo);
			for (int i = 0; i < DamageTotalInfo.Num(); i++)
			{
				FKSC_Shape2D_DamageTotalInfo damageInfo = DamageTotalInfo.Get(i);
				ExecuteDamageTotalInfo(damageInfo);
			}
		}
	}

	private void ExecuteDamageTotalInfo(FKSC_Shape2D_DamageTotalInfo damageInfo)
	{
		int sourceEntityId = damageInfo.SourceEntityId;
		int targetEntityId = damageInfo.TargetEntityId;
		int damageId = damageInfo.DamageId;
		int damageValue = damageInfo.DamageValue;
		long collisionDamageId = ShapeWorld.DA_Shape2D_World.CollisionDamageId0;
		IPinballRoleTotalInfo pinballRoleTotalInfo = null;
		int valueOrDefault = GetModel().GetRoleIdByEntityId(sourceEntityId).GetValueOrDefault();
		GetModel().RoleTotalMap.TryGetValue(valueOrDefault, out PinballRoleTotalInfo value);
		pinballRoleTotalInfo = value;
		if (sourceEntityId == targetEntityId && pinballRoleTotalInfo != null)
		{
			pinballRoleTotalInfo.DropCostHp += damageValue;
			return;
		}
		if (pinballRoleTotalInfo != null)
		{
			if (damageId == collisionDamageId)
			{
				GetModel().AttackTimes++;
			}
			else
			{
				GetModel().FullEnergyTimes++;
			}
		}
		int valueOrDefault2 = GetModel().GetRoleIdByEntityId(targetEntityId).GetValueOrDefault();
		GetModel().RoleTotalMap.TryGetValue(valueOrDefault2, out PinballRoleTotalInfo value2);
		pinballRoleTotalInfo = value2;
		if (pinballRoleTotalInfo != null)
		{
			pinballRoleTotalInfo.HitCostHp += damageValue;
		}
	}

	public void StartAutoLaunchTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		if (AutoLaunchTimer == null)
		{
			TimerSystemInstance flowTimeInstance = TimerSystem.FlowTimeInstance;
			TTimerAction val = (float _) =>
			{
				LaunchBall();
			};
			PinballWorldConfig value = GetModel().WorldConfigCache.Value;
			AutoLaunchTimer = flowTimeInstance.Delay(val, (float)value.ForceLaunchTime, (Stat)null, (string)null, true, 1f);
		}
	}

	public void StopAutoLaunchTimer()
	{
		if (AutoLaunchTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(AutoLaunchTimer);
			AutoLaunchTimer = null;
		}
	}

	private void TryTriggerDeathrattle(int creatureDataId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		IPinballBattleCombatInfo entity = GetModel().GetEntity(creatureDataId);
		if (entity == null || entity.EntityType != EPinballBattleEntityType.Drop)
		{
			return;
		}
		int configId = ((IPinballBattleActivityEntityInfo)entity).ConfigId;
		Nullable commonItemConfigByConfigId = PinballBattleConfig.Instance.GetCommonItemConfigByConfigId(configId);
		if (!commonItemConfigByConfigId.HasValue)
		{
			return;
		}
		PinballBattleConfig instance = PinballBattleConfig.Instance;
		PinballCommonItem value = commonItemConfigByConfigId.Value;
		Nullable deathrattleConfig = instance.GetDeathrattleConfig(value.Deathrattle);
		if (!deathrattleConfig.HasValue)
		{
			return;
		}
		PinballDeathrattle value2 = deathrattleConfig.Value;
		if (value2.Type != 2)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			value2 = deathrattleConfig.Value;
			if (num2 >= value2.BuffIdListLength)
			{
				break;
			}
			value2 = deathrattleConfig.Value;
			int configId2 = value2.BuffIdList(num);
			Nullable effectConfig = PinballBattleConfig.Instance.GetEffectConfig(configId2);
			if (effectConfig.HasValue)
			{
				PinballEffect value3 = effectConfig.Value;
				switch (value3.Type)
				{
				case 1:
					value3 = effectConfig.Value;
					ApplyBuffToAllies(value3.Param1);
					break;
				case 2:
					ApplyBuffToEnemies(effectConfig.Value);
					break;
				}
			}
			num++;
		}
	}

	private void ApplyBuffToAllies(string buffIdStr)
	{
		foreach (int item in ParseNumberArray(buffIdStr))
		{
			AKSC_Shape2D_Entity_Player[] kscPlayerEntities = KscPlayerEntities;
			foreach (AKSC_Shape2D_Entity_Player val in kscPlayerEntities)
			{
				KuroSimpleCombatController.Instance.ModifyBuffAsync(((AKSC_Entity)val).EntityId_, isAdd: true, item);
			}
		}
	}

	private void ApplyBuffToEnemies(PinballEffect buffEffect)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		List<IPinballBattleCombatInfo> list = new List<IPinballBattleCombatInfo>();
		GetModel().GetAllEntities(list);
		List<int> list2 = ParseNumberArray(buffEffect.Param2);
		List<int> list3 = ParseNumberArray(buffEffect.Param1);
		foreach (IPinballBattleCombatInfo item in list)
		{
			if (item.EntityType != EPinballBattleEntityType.Monster || !(item is IPinballBattleActivityEntityInfo pinballBattleActivityEntityInfo))
			{
				continue;
			}
			int? logicProxy = GetModel().GetLogicProxy(item.Uid);
			if (!logicProxy.HasValue)
			{
				Log.Instance.Error((ELogModule)335, (ELogAuthor)91, $"获取怪物实体Id失败！ConfigId: {pinballBattleActivityEntityInfo.ConfigId}, Uid: {item.Uid}", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			Nullable pinballMonsterConfigById = PinballConfig.Instance.GetPinballMonsterConfigById(pinballBattleActivityEntityInfo.ConfigId);
			if (!pinballMonsterConfigById.HasValue)
			{
				Log.Instance.Error((ELogModule)335, (ELogAuthor)91, $"获取怪物配置失败！ConfigId: {pinballBattleActivityEntityInfo.ConfigId}", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			PinballConfig instance = PinballConfig.Instance;
			PinballMonster value = pinballMonsterConfigById.Value;
			Nullable pinballMonsterTypeConfigById = instance.GetPinballMonsterTypeConfigById(value.MonsterType);
			if (!pinballMonsterTypeConfigById.HasValue)
			{
				Log instance2 = Log.Instance;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
				defaultInterpolatedStringHandler.AppendLiteral("获取怪物类型配置失败！ConfigId: ");
				defaultInterpolatedStringHandler.AppendFormatted(pinballBattleActivityEntityInfo.ConfigId);
				defaultInterpolatedStringHandler.AppendLiteral(", MonsterTypeId: ");
				value = pinballMonsterConfigById.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.MonsterType);
				instance2.Error((ELogModule)335, (ELogAuthor)91, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
				continue;
			}
			PinballMonsterType value2 = pinballMonsterTypeConfigById.Value;
			if (!list2.Contains(value2.RiskType))
			{
				continue;
			}
			foreach (int item2 in list3)
			{
				KuroSimpleCombatController.Instance.ModifyBuffAsync(logicProxy.Value, isAdd: true, item2);
			}
		}
	}

	private List<int> ParseNumberArray(string str)
	{
		string text = str.Replace("[", "").Replace("]", "").Trim();
		if (string.IsNullOrEmpty(text))
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i].Trim(), out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public void AddRoleChargeMaxEffectBuff(int roleId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		AKSC_Entity? obj = GetModel().GetKscEntityByRoleId(roleId)?.KscEntity;
		AKSC_Shape2D_Entity_Player val = (AKSC_Shape2D_Entity_Player)(object)((obj is AKSC_Shape2D_Entity_Player) ? obj : null);
		if (val != null && val.IsPlayerAlive)
		{
			KuroSimpleCombatController instance = KuroSimpleCombatController.Instance;
			int entityId_ = ((AKSC_Entity)val).EntityId_;
			PinballWorldConfig value = GetModel().WorldConfigCache.Value;
			instance.ModifyBuffAsync(entityId_, isAdd: true, value.RoleChargeMaxBuffId);
		}
	}

	public void RemoveRoleChargeMaxEffectBuff(int roleId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		AKSC_Entity? obj = GetModel().GetKscEntityByRoleId(roleId)?.KscEntity;
		AKSC_Shape2D_Entity_Player val = (AKSC_Shape2D_Entity_Player)(object)((obj is AKSC_Shape2D_Entity_Player) ? obj : null);
		if (val != null)
		{
			KuroSimpleCombatController instance = KuroSimpleCombatController.Instance;
			int entityId_ = ((AKSC_Entity)val).EntityId_;
			PinballWorldConfig value = GetModel().WorldConfigCache.Value;
			instance.ModifyBuffAsync(entityId_, isAdd: false, value.RoleChargeMaxBuffId);
		}
	}

	private void UpdateTranslucentSortPriority(AKSC_Shape2D_Entity_Player kscPlayer, int roleId, int? priority = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		int? roleSlotIndex = GetModel().GetRoleSlotIndex(roleId);
		int num = GetModel().FormationData?.Count ?? 0;
		if (!roleSlotIndex.HasValue || num == 0)
		{
			return;
		}
		TArray<UActorComponent> val = ((AActor)kscPlayer).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonRendererComponent.StaticClass()));
		int num2 = val.Num();
		FName val2 = new FName("SpineShadow");
		for (int i = 0; i < num2; i++)
		{
			USpineSkeletonRendererComponent val3 = (USpineSkeletonRendererComponent)val.Get(i);
			int num3 = priority ?? ((num - roleSlotIndex.Value) * 2 + 1);
			if (((UnrealUObject)val3).GetFName() == val2)
			{
				((UPrimitiveComponent)val3).SetTranslucentSortPriority(num3 - 1);
			}
			else
			{
				((UPrimitiveComponent)val3).SetTranslucentSortPriority(num3);
			}
		}
	}

	public bool HasAnyPlayerUseSkill()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		AKSC_Shape2D_Entity_Player[] kscPlayerEntities = KscPlayerEntities;
		for (int i = 0; i < kscPlayerEntities.Length; i++)
		{
			UKSC_SkillComp skillComp_ = ((AKSC_Entity)kscPlayerEntities[i]).SkillComp_;
			TArray<UKSC_Skill> val = ((skillComp_ != null) ? skillComp_.Skills_ : null);
			if (val == null || val.Num() <= 0)
			{
				continue;
			}
			for (int j = 0; j < val.Num(); j++)
			{
				EKSC_Skill_State skillState_ = val.Get(j).SkillState_;
				if ((int)skillState_ != 0 && (int)skillState_ != 4 && (int)skillState_ != 5 && (int)skillState_ != 6)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsInDashCd()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		UKSC_Shape2D_World? shapeWorld = ShapeWorld;
		AKSC_Shape2D_Entity_Player val = ((shapeWorld != null) ? shapeWorld.CurrentPlayer : null);
		if (val == null)
		{
			return false;
		}
		UKSC_SkillComp skillComp_ = ((AKSC_Entity)val).SkillComp_;
		TArray<UKSC_Skill> val2 = ((skillComp_ != null) ? skillComp_.Skills_ : null);
		if (val2 == null || val2.Num() <= 1)
		{
			return false;
		}
		return (int)val2.Get(1).SkillState_ > 0;
	}

	public float? GetDashNeedCost()
	{
		UKSC_Shape2D_World? shapeWorld = ShapeWorld;
		AKSC_Shape2D_Entity_Player val = ((shapeWorld != null) ? shapeWorld.CurrentPlayer : null);
		if (val == null)
		{
			return null;
		}
		UKSC_SkillComp skillComp_ = ((AKSC_Entity)val).SkillComp_;
		TArray<UKSC_Skill> val2 = ((skillComp_ != null) ? skillComp_.Skills_ : null);
		if (val2 == null || val2.Num() <= 1)
		{
			return null;
		}
		UKSC_DA_Skill daSkill_ = val2.Get(1).DaSkill_;
		if (daSkill_ == null)
		{
			return null;
		}
		return daSkill_.CustomCostValue;
	}

	private void EnterFixCamera(Vector location, Rotator rotation, float fov)
	{
		if (!IsInFixCamera)
		{
			IsInFixCamera = true;
			CameraController.Instance.MainModel.SceneCamera?.PlayerComponent?.EnterFixSceneSubCamera(location, rotation, fov, 0f, 0f, ESceneSubCameraType.Fix, null, (EViewTargetBlendFunction)0, 0f, (EViewTargetBlendFunction)0, 0f, false, null, false);
		}
	}

	private void ExitFixCamera()
	{
		if (IsInFixCamera)
		{
			IsInFixCamera = false;
			CameraController.Instance.MainModel.SceneCamera?.PlayerComponent?.ExitFixSceneSubCamera();
		}
	}

	private void ClearAllBullets()
	{
		UBulletWorld val = BulletModel.Instance?.GetKuroBulletWorld();
		if (val == null)
		{
			return;
		}
		foreach (KscEntityHandle value in GetModel().KscEntities.Values)
		{
			if (value?.KscEntity != null)
			{
				val.DestroyAllBulletsByOwner((AActor)(object)value.KscEntity);
			}
		}
	}

	public void SetSpineCompTickEnabled(AKSC_Entity kscEntity, bool enabled)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)kscEntity).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonAnimationComponent.StaticClass()));
		USpineSkeletonAnimationComponent val = (USpineSkeletonAnimationComponent)(object)((componentByClass is USpineSkeletonAnimationComponent) ? componentByClass : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			((UActorComponent)val).SetComponentTickEnabled(enabled);
			if (enabled)
			{
				((UActorComponent)val).SetTickableWhenPaused(false);
			}
		}
		UActorComponent componentByClass2 = ((AActor)kscEntity).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonRendererComponent.StaticClass()));
		USpineSkeletonRendererComponent val2 = (USpineSkeletonRendererComponent)(object)((componentByClass2 is USpineSkeletonRendererComponent) ? componentByClass2 : null);
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			((UActorComponent)val2).SetComponentTickEnabled(enabled);
			if (enabled)
			{
				((UActorComponent)val2).SetTickableWhenPaused(false);
			}
		}
	}

	public void OnAllCurWaveMachineSpawned()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		foreach (AKSC_Entity spawnedEntity in GetModel().CurWaveMachineTracker.SpawnedEntities)
		{
			UActorComponent componentByClass = ((AActor)spawnedEntity).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USpineSkeletonAnimationComponent.StaticClass()));
			USpineSkeletonAnimationComponent val = (USpineSkeletonAnimationComponent)(object)((componentByClass is USpineSkeletonAnimationComponent) ? componentByClass : null);
			if (val != null && ((UnrealObject)val).IsValid() && ((AActor)spawnedEntity).ActorHasTag(FNameUtil.GetDynamicFName("SyncAnim").Value))
			{
				val.SetAnimation(0, "Stand01", true);
			}
		}
	}

	public void ClearGame(bool exitCamera = false)
	{
		ClearAllBullets();
		UKSC_Shape2D_World? shapeWorld = ShapeWorld;
		if (shapeWorld != null)
		{
			shapeWorld.SetGameEnd();
		}
		AKSC_Shape2D_Entity_Player[] kscPlayerEntities = KscPlayerEntities;
		foreach (AKSC_Shape2D_Entity_Player val in kscPlayerEntities)
		{
			if (val != null)
			{
				((AKSC_Entity)val).SetEntityActive(false);
			}
		}
		EntityRedirectFilter.PreReset();
		if (exitCamera)
		{
			ExitFixCamera();
		}
	}

	public PinballBattleSubController()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
	}
}
