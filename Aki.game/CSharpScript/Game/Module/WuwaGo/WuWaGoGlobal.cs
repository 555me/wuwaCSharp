using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoGlobal : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMontage_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UAnimMontage> _003C_003Et__builder;

		public string path;

		private Awaiter<UAnimMontage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UAnimMontage result;
			try
			{
				Awaiter<UAnimMontage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				}
				if (path != null && !StringUtils.IsBlank(path))
				{
					AkiUniTask<UAnimMontage?> tcs = new AkiUniTask<UAnimMontage>();
					UniTask<UAnimMontage> task = tcs.GetTask();
					ResourceSystem.Instance.LoadAsync<UAnimMontage>(path, (Action<UAnimMontage, string>)((UAnimMontage? res, string _) =>
					{
						tcs.TrySetResult(res);
					}), 100, "js_undefined");
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAnimMontage>, _003CLoadMontage_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_00ba;
				}
				result = null;
				goto end_IL_0007;
				IL_00ba:
				UAnimMontage result2 = val.GetResult();
				result = ((result2 != null && ((UnrealObject)result2).IsValid()) ? result2 : null);
				end_IL_0007:;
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
	private struct _003CLoadMontageArray_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<UAnimMontage>> _003C_003Et__builder;

		public TArray<TSoftObjectPtr<UAnimMontage>> softPtr;

		private Awaiter<UAnimMontage[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<UAnimMontage> result;
			try
			{
				Awaiter<UAnimMontage[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				}
				if (softPtr != null)
				{
					int num2 = softPtr.Num();
					List<UniTask<UAnimMontage>> list = new List<UniTask<UAnimMontage>>();
					for (int i = 0; i < num2; i++)
					{
						TSoftObjectPtr<UAnimMontage> val2 = softPtr.Get(i);
						string text = ((val2 != null) ? ((FSoftObjectPtr)val2).ToAssetPathName() : null);
						if (text != null && !StringUtils.IsBlank(text))
						{
							AkiUniTask<UAnimMontage?> tcs = new AkiUniTask<UAnimMontage>();
							list.Add(tcs.GetTask());
							ResourceSystem.Instance.LoadAsync<UAnimMontage>(text, (Action<UAnimMontage, string>)((UAnimMontage? res, string _) =>
							{
								tcs.TrySetResult(res);
							}), 100, "js_undefined");
						}
					}
					val = UniTask.WhenAll<UAnimMontage>((IEnumerable<UniTask<UAnimMontage>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAnimMontage[]>, _003CLoadMontageArray_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_010b;
				}
				result = new List<UAnimMontage>();
				goto end_IL_0007;
				IL_010b:
				UAnimMontage[] result2 = val.GetResult();
				List<UAnimMontage> list2 = new List<UAnimMontage>();
				UAnimMontage[] array = result2;
				foreach (UAnimMontage val3 in array)
				{
					if (val3 != null && ((UnrealObject)val3).IsValid())
					{
						list2.Add(val3);
					}
				}
				result = list2;
				end_IL_0007:;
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
	private struct _003CLoadMontageMap_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Dictionary<EWuWaGoClimbMontage, UAnimMontage>> _003C_003Et__builder;

		public TMap<TEnumAsByte<EWuWaGoClimbMontage>, TSoftObjectPtr<UAnimMontage>> softMap;

		private Dictionary<EWuWaGoClimbMontage, UAnimMontage> _003Cresult_003E5__2;

		private Awaiter<(EWuWaGoClimbMontage Key, UAnimMontage Montage)[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Dictionary<EWuWaGoClimbMontage, UAnimMontage> result;
			try
			{
				Awaiter<(EWuWaGoClimbMontage, UAnimMontage)[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013a;
				}
				_003Cresult_003E5__2 = new Dictionary<EWuWaGoClimbMontage, UAnimMontage>();
				if (softMap != null)
				{
					int num2 = softMap.Num();
					List<UniTask<(EWuWaGoClimbMontage, UAnimMontage)>> list = new List<UniTask<(EWuWaGoClimbMontage, UAnimMontage)>>();
					for (int i = 0; i < num2; i++)
					{
						TEnumAsByte<EWuWaGoClimbMontage> key = softMap.GetKey(i);
						TSoftObjectPtr<UAnimMontage> val2 = softMap.Get(key);
						string text = ((val2 != null) ? ((FSoftObjectPtr)val2).ToAssetPathName() : null);
						if (text != null && !StringUtils.IsBlank(text))
						{
							EWuWaGoClimbMontage capturedKey = TEnumAsByte<EWuWaGoClimbMontage>.op_Implicit(key);
							AkiUniTask<(EWuWaGoClimbMontage Key, UAnimMontage? Montage)> tcs = new AkiUniTask<(EWuWaGoClimbMontage, UAnimMontage)>();
							list.Add(tcs.GetTask());
							ResourceSystem.Instance.LoadAsync<UAnimMontage>(text, (Action<UAnimMontage, string>)((UAnimMontage? res, string _) =>
							{
								tcs.TrySetResult((capturedKey, res));
							}), 100, "js_undefined");
						}
					}
					val = UniTask.WhenAll<(EWuWaGoClimbMontage, UAnimMontage)>((IEnumerable<UniTask<(EWuWaGoClimbMontage, UAnimMontage)>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(EWuWaGoClimbMontage, UAnimMontage)[]>, _003CLoadMontageMap_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_013a;
				}
				result = _003Cresult_003E5__2;
				goto end_IL_0007;
				IL_013a:
				(EWuWaGoClimbMontage, UAnimMontage)[] result2 = val.GetResult();
				for (int num3 = 0; num3 < result2.Length; num3++)
				{
					(EWuWaGoClimbMontage, UAnimMontage) tuple = result2[num3];
					UAnimMontage item = tuple.Item2;
					if (item != null && ((UnrealObject)item).IsValid())
					{
						_003Cresult_003E5__2[tuple.Item1] = tuple.Item2;
					}
				}
				result = _003Cresult_003E5__2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = null;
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
	private struct _003CLoadSettingData_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BP_WuWaGo_C> _003C_003Et__builder;

		private Awaiter<BP_WuWaGo_C?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BP_WuWaGo_C settingDataAsset2;
			try
			{
				Awaiter<BP_WuWaGo_C> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c5;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0176;
				}
				BP_WuWaGo_C? settingDataAsset = _settingDataAsset;
				if (settingDataAsset == null || !((UnrealObject)settingDataAsset).IsValid())
				{
					CustomPromise<BP_WuWaGo_C?> loadType = new CustomPromise<BP_WuWaGo_C>();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)23), (Action)(() =>
					{
						ResourceSystem.Instance.LoadAsync<BP_WuWaGo_C>("/Game/Aki/Data/Gameplay/WuWaGo/DA_WuWaGo.DA_WuWaGo", (Action<BP_WuWaGo_C, string>)((BP_WuWaGo_C? result, string _) =>
						{
							loadType.SetResult(result);
						}), 100, "js_undefined");
					}), "js_undefined");
					val = loadType.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BP_WuWaGo_C>, _003CLoadSettingData_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00c5;
				}
				settingDataAsset2 = _settingDataAsset;
				goto end_IL_0007;
				IL_00c5:
				_settingDataAsset = val.GetResult();
				BP_WuWaGo_C? settingDataAsset3 = _settingDataAsset;
				if (settingDataAsset3 != null && ((UnrealObject)settingDataAsset3).IsValid())
				{
					UniTask val3 = PreloadRoleAnimations();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSettingData_003Ed__17>(ref val2, ref this);
						return;
					}
					goto IL_0176;
				}
				Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "Load Setting Failed", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Data/Gameplay/WuWaGo/DA_WuWaGo.DA_WuWaGo")));
				settingDataAsset2 = _settingDataAsset;
				goto end_IL_0007;
				IL_0176:
				val2.GetResult();
				PreloadAudioEvents(_settingDataAsset);
				settingDataAsset2 = _settingDataAsset;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(settingDataAsset2);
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
	private struct _003CPreloadAlertMontage_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BP_WuWaGo_C setting;

		private Awaiter<UAnimMontage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UAnimMontage> val;
				if (num != 0)
				{
					val = LoadMontage(((FSoftObjectPtr)setting.AlertMontage).ToAssetPathName()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAnimMontage>, _003CPreloadAlertMontage_003Ed__38>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				_alertMontage = val.GetResult();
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
	private struct _003CPreloadIdleMontage_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BP_WuWaGo_C setting;

		private Awaiter<UAnimMontage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UAnimMontage> val;
				if (num != 0)
				{
					val = LoadMontage(((FSoftObjectPtr)setting.IdleMontage).ToAssetPathName()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAnimMontage>, _003CPreloadIdleMontage_003Ed__39>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				_idleMontage = val.GetResult();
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
	private struct _003CPreloadMainControlPullRodMontages_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BP_WuWaGo_C setting;

		private Awaiter<(UAnimMontage, UAnimMontage)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<(UAnimMontage, UAnimMontage)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<UAnimMontage, UAnimMontage>(LoadMontage(((FSoftObjectPtr)setting.MainControlPullRodOpenMontage).ToAssetPathName()), LoadMontage(((FSoftObjectPtr)setting.MainControlPullRodCloseMontage).ToAssetPathName())).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UAnimMontage, UAnimMontage)>, _003CPreloadMainControlPullRodMontages_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(UAnimMontage, UAnimMontage) result = val.GetResult();
				UAnimMontage item = result.Item1;
				UAnimMontage item2 = result.Item2;
				_mainControlPullRodOpenMontage = item;
				_mainControlPullRodCloseMontage = item2;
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
	private struct _003CPreloadOneRoleAnim_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SWuWaGoRoleAnim anim;

		public EWuWaGoRoleType type;

		private Awaiter<(List<UAnimMontage>, List<UAnimMontage>, List<UAnimMontage>, Dictionary<EWuWaGoClimbMontage, UAnimMontage>)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<(List<UAnimMontage>, List<UAnimMontage>, List<UAnimMontage>, Dictionary<EWuWaGoClimbMontage, UAnimMontage>)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<List<UAnimMontage>, List<UAnimMontage>, List<UAnimMontage>, Dictionary<EWuWaGoClimbMontage, UAnimMontage>>(LoadMontageArray(anim.Attack), LoadMontageArray(anim.Death), LoadMontageArray(anim.BeHit), LoadMontageMap(anim.Climb)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(List<UAnimMontage>, List<UAnimMontage>, List<UAnimMontage>, Dictionary<EWuWaGoClimbMontage, UAnimMontage>)>, _003CPreloadOneRoleAnim_003Ed__40>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				var (value, value2, value3, value4) = val.GetResult();
				_roleAttackAnimMap[type] = value;
				_roleDeathAnimMap[type] = value2;
				_roleBeHitAnimMap[type] = value3;
				_roleClimbAnimMap[type] = value4;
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
	private struct _003CPreloadRoleAnimations_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				}
				BP_WuWaGo_C settingDataAsset = _settingDataAsset;
				if (settingDataAsset != null && ((UnrealObject)settingDataAsset).IsValid())
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[7]
					{
						PreloadOneRoleAnim((EWuWaGoRoleType)0, settingDataAsset.MainControlAnim),
						PreloadOneRoleAnim((EWuWaGoRoleType)2, settingDataAsset.MoveMonsterAnim),
						PreloadOneRoleAnim((EWuWaGoRoleType)1, settingDataAsset.StaticMonsterAnim),
						PreloadMainControlPullRodMontages(settingDataAsset),
						PreloadSpikeFallMontage(settingDataAsset),
						PreloadAlertMontage(settingDataAsset),
						PreloadIdleMontage(settingDataAsset)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadRoleAnimations_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00ef;
				}
				goto end_IL_0007;
				IL_00ef:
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
	private struct _003CPreloadSpikeFallMontage_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BP_WuWaGo_C setting;

		private Awaiter<UAnimMontage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UAnimMontage> val;
				if (num != 0)
				{
					val = LoadMontage(((FSoftObjectPtr)setting.SpikeFallMontage).ToAssetPathName()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UAnimMontage>, _003CPreloadSpikeFallMontage_003Ed__37>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				_spikeFallMontage = val.GetResult();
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

	private const string SETTING_DA_PATH = "/Game/Aki/Data/Gameplay/WuWaGo/DA_WuWaGo.DA_WuWaGo";

	private static BP_WuWaGo_C? _settingDataAsset;

	private static Dictionary<EWuWaGoRoleType, List<UAnimMontage>>? _roleAttackAnimMap;

	private static Dictionary<EWuWaGoRoleType, List<UAnimMontage>>? _roleDeathAnimMap;

	private static Dictionary<EWuWaGoRoleType, List<UAnimMontage>>? _roleBeHitAnimMap;

	private static Dictionary<EWuWaGoRoleType, Dictionary<EWuWaGoClimbMontage, UAnimMontage>>? _roleClimbAnimMap;

	private static UAnimMontage? _mainControlPullRodOpenMontage;

	private static UAnimMontage? _mainControlPullRodCloseMontage;

	private static UAnimMontage? _spikeFallMontage;

	private static UAnimMontage? _alertMontage;

	private static UAnimMontage? _idleMontage;

	private static HashSet<string>? _preloadedAudioEvents;

	public static BP_WuWaGo_C? Setting
	{
		get
		{
			if (_settingDataAsset == null)
			{
				Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "SettingDataAsset is null", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return _settingDataAsset;
		}
	}

	static WuWaGoGlobal()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_roleAttackAnimMap = new Dictionary<EWuWaGoRoleType, List<UAnimMontage>>();
		_roleDeathAnimMap = new Dictionary<EWuWaGoRoleType, List<UAnimMontage>>();
		_roleBeHitAnimMap = new Dictionary<EWuWaGoRoleType, List<UAnimMontage>>();
		_roleClimbAnimMap = new Dictionary<EWuWaGoRoleType, Dictionary<EWuWaGoClimbMontage, UAnimMontage>>();
		_preloadedAudioEvents = new HashSet<string>();
	}

	public static void ResetStaticDefaultValue()
	{
		ReleaseAudioEvents();
		_settingDataAsset = null;
		_roleAttackAnimMap = null;
		_roleDeathAnimMap = null;
		_roleBeHitAnimMap = null;
		_roleClimbAnimMap = null;
		_mainControlPullRodOpenMontage = null;
		_mainControlPullRodCloseMontage = null;
		_spikeFallMontage = null;
		_alertMontage = null;
		_idleMontage = null;
		_preloadedAudioEvents = null;
	}

	[AsyncStateMachine(typeof(_003CLoadSettingData_003Ed__17))]
	public static UniTask<BP_WuWaGo_C?> LoadSettingData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSettingData_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BP_WuWaGo_C>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSettingData_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void ClearSettingData()
	{
		ReleaseAudioEvents();
		_settingDataAsset = null;
		_roleAttackAnimMap?.Clear();
		_roleDeathAnimMap?.Clear();
		_roleBeHitAnimMap?.Clear();
		_roleClimbAnimMap?.Clear();
		_mainControlPullRodOpenMontage = null;
		_mainControlPullRodCloseMontage = null;
		_spikeFallMontage = null;
		_alertMontage = null;
		_idleMontage = null;
	}

	public static string? GetRoleClassPath(EWuWaGoRoleType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		string result = null;
		switch ((int)type)
		{
		case 0:
		{
			BP_WuWaGo_C? setting3 = Setting;
			result = ((setting3 != null) ? ((FSoftObjectPtr)setting3.MainControlClass).ToAssetPathName() : null);
			break;
		}
		case 1:
		{
			BP_WuWaGo_C? setting2 = Setting;
			result = ((setting2 != null) ? ((FSoftObjectPtr)setting2.StaticMonsterClass).ToAssetPathName() : null);
			break;
		}
		case 2:
		{
			BP_WuWaGo_C? setting = Setting;
			result = ((setting != null) ? ((FSoftObjectPtr)setting.MoveMonsterClass).ToAssetPathName() : null);
			break;
		}
		}
		return result;
	}

	public static string? GetRoleAnimClassPath(EWuWaGoRoleType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		string result = null;
		switch ((int)type)
		{
		case 0:
		{
			BP_WuWaGo_C? setting2 = Setting;
			result = ((setting2 != null) ? ((FSoftObjectPtr)setting2.MainControlAnimationBlueprint).ToAssetPathName() : null);
			break;
		}
		case 2:
		{
			BP_WuWaGo_C? setting = Setting;
			result = ((setting != null) ? ((FSoftObjectPtr)setting.MoveMonsterAnimationBlueprint).ToAssetPathName() : null);
			break;
		}
		}
		return result;
	}

	public static string? GetMonsterAttackRangeEffect(EWuWaGoRoleType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		string result = null;
		switch ((int)type)
		{
		case 1:
		{
			BP_WuWaGo_C? setting2 = Setting;
			result = ((setting2 != null) ? ((FSoftObjectPtr)setting2.StaticMonsterAttackRangeEffect).ToAssetPathName() : null);
			break;
		}
		case 2:
		{
			BP_WuWaGo_C? setting = Setting;
			result = ((setting != null) ? ((FSoftObjectPtr)setting.MoveMonsterAttackRangeEffect).ToAssetPathName() : null);
			break;
		}
		}
		return result;
	}

	public static string? GetAppliqueMaterialPath(EWuWaGoGridLinkType linkType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		if (Setting == null)
		{
			return null;
		}
		string result = null;
		switch (linkType - 1)
		{
		case 4:
			result = ((FSoftObjectPtr)Setting.AllLinkGridMaterial).ToAssetPathName();
			break;
		case 0:
			result = ((FSoftObjectPtr)Setting.SingleLinkGridMaterial).ToAssetPathName();
			break;
		case 1:
			result = ((FSoftObjectPtr)Setting.RightAngleLinkGridMaterial).ToAssetPathName();
			break;
		case 3:
			result = ((FSoftObjectPtr)Setting.StraightLinkGridMaterial).ToAssetPathName();
			break;
		case 2:
			result = ((FSoftObjectPtr)Setting.ThreeLinkGridMaterial).ToAssetPathName();
			break;
		}
		return result;
	}

	public static List<UAnimMontage> GetRoleAttackAnimations(EWuWaGoRoleType type)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EWuWaGoRoleType, List<UAnimMontage>>? roleAttackAnimMap = _roleAttackAnimMap;
		return ((roleAttackAnimMap != null) ? roleAttackAnimMap.GetValueOrDefault(type) : null) ?? new List<UAnimMontage>();
	}

	public static List<UAnimMontage> GetRoleDeathAnimations(EWuWaGoRoleType type)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EWuWaGoRoleType, List<UAnimMontage>>? roleDeathAnimMap = _roleDeathAnimMap;
		return ((roleDeathAnimMap != null) ? roleDeathAnimMap.GetValueOrDefault(type) : null) ?? new List<UAnimMontage>();
	}

	public static List<UAnimMontage> GetRoleBeHitAnimations(EWuWaGoRoleType type)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EWuWaGoRoleType, List<UAnimMontage>>? roleBeHitAnimMap = _roleBeHitAnimMap;
		return ((roleBeHitAnimMap != null) ? roleBeHitAnimMap.GetValueOrDefault(type) : null) ?? new List<UAnimMontage>();
	}

	public static UAnimMontage? GetRoleClimbMontage(EWuWaGoRoleType type, EWuWaGoClimbMontage action)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EWuWaGoRoleType, Dictionary<EWuWaGoClimbMontage, UAnimMontage>>? roleClimbAnimMap = _roleClimbAnimMap;
		if (roleClimbAnimMap == null)
		{
			return null;
		}
		return roleClimbAnimMap.GetValueOrDefault(type)?.GetValueOrDefault(action);
	}

	public static UAnimMontage? GetMainControlPullRodMontageByState(EGameplayEntityState currentState)
	{
		return currentState switch
		{
			EGameplayEntityState.Normal => _mainControlPullRodOpenMontage, 
			EGameplayEntityState.Activated => _mainControlPullRodCloseMontage, 
			_ => (UAnimMontage?)null, 
		};
	}

	public static UAnimMontage? GetSpikeFallMontage()
	{
		return _spikeFallMontage;
	}

	public static UAnimMontage? GetAlertMontage()
	{
		return _alertMontage;
	}

	public static UAnimMontage? GetIdleMontage()
	{
		return _idleMontage;
	}

	public static string? GetAudioEvent(EWuWaGoAudioEventIndex index)
	{
		TArray<string> val = Setting?.AudioEvents;
		if (val == null || index < EWuWaGoAudioEventIndex.MovableFloorMove || (int)index >= val.Num())
		{
			return null;
		}
		return ParseAudioEventName(val.Get((int)index));
	}

	[AsyncStateMachine(typeof(_003CPreloadRoleAnimations_003Ed__32))]
	private static UniTask PreloadRoleAnimations()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadRoleAnimations_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadRoleAnimations_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void PreloadAudioEvents(BP_WuWaGo_C? setting)
	{
		TArray<string> val = setting?.AudioEvents;
		if (val == null)
		{
			return;
		}
		for (int i = 0; i < val.Num(); i++)
		{
			string text = ParseAudioEventName(val.Get(i));
			if (text != null)
			{
				HashSet<string>? preloadedAudioEvents = _preloadedAudioEvents;
				if (preloadedAudioEvents == null || !preloadedAudioEvents.Contains(text))
				{
					AudioSystem.Instance.PreloadAudioEvent(text);
					_preloadedAudioEvents?.Add(text);
				}
			}
		}
	}

	private static void ReleaseAudioEvents()
	{
		if (_preloadedAudioEvents == null)
		{
			return;
		}
		foreach (string preloadedAudioEvent in _preloadedAudioEvents)
		{
			AudioSystem.Instance.ReleaseAudioEvent(preloadedAudioEvent);
		}
		_preloadedAudioEvents.Clear();
	}

	private static string? ParseAudioEventName(string? source)
	{
		if (source == null || StringUtils.IsBlank(source))
		{
			return null;
		}
		string text = AudioSystem.Instance.parseAudioEventPath(source);
		if (!(text == "none"))
		{
			return text;
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CPreloadMainControlPullRodMontages_003Ed__36))]
	private static UniTask PreloadMainControlPullRodMontages(BP_WuWaGo_C setting)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadMainControlPullRodMontages_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.setting = setting;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadMainControlPullRodMontages_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadSpikeFallMontage_003Ed__37))]
	private static UniTask PreloadSpikeFallMontage(BP_WuWaGo_C setting)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadSpikeFallMontage_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.setting = setting;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadSpikeFallMontage_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadAlertMontage_003Ed__38))]
	private static UniTask PreloadAlertMontage(BP_WuWaGo_C setting)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadAlertMontage_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.setting = setting;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadAlertMontage_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadIdleMontage_003Ed__39))]
	private static UniTask PreloadIdleMontage(BP_WuWaGo_C setting)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadIdleMontage_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.setting = setting;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadIdleMontage_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadOneRoleAnim_003Ed__40))]
	private static UniTask PreloadOneRoleAnim(EWuWaGoRoleType type, SWuWaGoRoleAnim anim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadOneRoleAnim_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.type = type;
		obj.anim = anim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadOneRoleAnim_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMontageArray_003Ed__41))]
	private static UniTask<List<UAnimMontage>> LoadMontageArray(TArray<TSoftObjectPtr<UAnimMontage>>? softPtr)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMontageArray_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<UAnimMontage>>.Create();
		obj.softPtr = softPtr;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMontageArray_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMontageMap_003Ed__42))]
	private static UniTask<Dictionary<EWuWaGoClimbMontage, UAnimMontage>> LoadMontageMap(TMap<TEnumAsByte<EWuWaGoClimbMontage>, TSoftObjectPtr<UAnimMontage>>? softMap)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMontageMap_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Dictionary<EWuWaGoClimbMontage, UAnimMontage>>.Create();
		obj.softMap = softMap;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMontageMap_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMontage_003Ed__43))]
	private static UniTask<UAnimMontage?> LoadMontage(string? path = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMontage_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UAnimMontage>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMontage_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
