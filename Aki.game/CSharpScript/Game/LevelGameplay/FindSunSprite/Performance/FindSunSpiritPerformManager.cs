using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.GamePlay.FindSunSpirit;
using CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.Level;
using CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.SunSpiritMove;
using CSharpScript.Game.Module.LevelLoading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance;

public class FindSunSpiritPerformManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySunSpiritPerformAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FindSunSpiritPerformManager _003C_003E4__this;

		public List<List<int>> successPaths;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FindSunSpiritPerformManager findSunSpiritPerformManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0379;
				}
				SunSpiritActionManager actionManager = findSunSpiritPerformManager.ActionManager;
				if (actionManager != null)
				{
					List<UniTask> list = new List<UniTask>();
					FindSunSpiritModel instance = FindSunSpiritModel.Instance;
					Rotator levelRotator = instance.LevelRotator;
					int levelWidth = instance.LevelConfig.LevelWidth;
					FindSunSpiritLevelPlay levelPlay = instance.LevelPlay;
					if (successPaths != null && successPaths.Count > 0)
					{
						List<FindSunSpiritEndTarget> levelEndTargetList = instance.LevelEndTargetList;
						int count = levelEndTargetList.Count;
						int num2 = levelPlay.SunSpiritNum - levelPlay.SunSpiritIndexSet.Count - successPaths.Count;
						List<List<int>>.Enumerator enumerator = successPaths.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								List<int> current = enumerator.Current;
								int num3 = current[0];
								if (!findSunSpiritPerformManager.StartGridIndexToSunSpiritMap.TryGetValue(num3, out EntityHandle value) || value == null || !value.IsInit)
								{
									continue;
								}
								List<ISunSpiritMoveParams> list2 = new List<ISunSpiritMoveParams>();
								float scaledHalfHeight = ((Entity)value.Entity).GetComponent<BaseActorComponent>().ScaledHalfHeight;
								for (int i = 1; i < current.Count; i++)
								{
									int num4 = current[i - 1];
									int num5 = current[i];
									ESunSpiritMovePerformType performType = (((int)Math.Floor((float)num4 / (float)levelWidth) == (int)Math.Floor((float)num5 / (float)levelWidth)) ? ESunSpiritMovePerformType.Run : ESunSpiritMovePerformType.Jump);
									Vector val2 = Vector.Create();
									findSunSpiritPerformManager.GetSunSpiritLocation(num5, scaledHalfHeight, val2);
									list2.Add(new SunSpiritMoveParams
									{
										MoveTarget = value,
										PerformType = performType,
										TargetLocation = val2,
										TargetRotator = levelRotator
									});
								}
								if (num2 < count)
								{
									FindSunSpiritEndTarget findSunSpiritEndTarget = levelEndTargetList[num2];
									Vector val3 = Vector.Create();
									val3.DeepCopy(findSunSpiritEndTarget.TargetLocation);
									val3.Z += (double)scaledHalfHeight;
									list2.Add(new SunSpiritMoveParams
									{
										MoveTarget = value,
										PerformType = ESunSpiritMovePerformType.Jump,
										TargetLocation = val3,
										TargetRotator = findSunSpiritEndTarget.TargetRotator,
										SuccessPerform = true
									});
									findSunSpiritPerformManager.FinishStartGridIndexSet.Add(num3);
									num2++;
								}
								if (list2.Count > 0)
								{
									CustomPromise<object?> promise = new CustomPromise<object>();
									actionManager.ExecuteSunSpiritMove(list2, () =>
									{
										promise.SetResult((object)null);
									});
									list.Add(UniTask<object>.op_Implicit(promise.Promise));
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
					Dictionary<int, EntityHandle>.Enumerator enumerator2 = findSunSpiritPerformManager.StartGridIndexToSunSpiritMap.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<int, EntityHandle> current2 = enumerator2.Current;
							int key = current2.Key;
							EntityHandle value2 = current2.Value;
							if (!findSunSpiritPerformManager.FinishStartGridIndexSet.Contains(key))
							{
								CustomPromise<object?> promise2 = new CustomPromise<object>();
								actionManager.ExecuteSunSpiritFail(value2, () =>
								{
									promise2.SetResult((object)null);
								});
								list.Add(UniTask<object>.op_Implicit(promise2.Promise));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySunSpiritPerformAsync_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_0379;
				}
				goto end_IL_000e;
				IL_0379:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CRefreshLevelFloor_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FindSunSpiritPerformManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FindSunSpiritPerformManager findSunSpiritPerformManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0136;
				}
				if (findSunSpiritPerformManager.LevelFloor == null)
				{
					FindSunSpiritModel instance = FindSunSpiritModel.Instance;
					findSunSpiritPerformManager.LevelFloor = new FindSunSpiritLevelFloor();
					Rotator val2 = Rotator.Create(0f, 0f, 90f);
					val2.AdditionEqual((IRotator)(object)instance.LevelRotator);
					Vector val3 = Vector.Create();
					val3.Y += (double)(findSunSpiritPerformManager.LevelFloorGridSize / 2);
					instance.LevelQuat.RotateVector(val3, val3);
					val3.AdditionEqual(instance.LevelPosition);
					UniTask val4 = findSunSpiritPerformManager.LevelFloor.SpawnFloorAsync(findSunSpiritPerformManager.LevelFloorPath, Transform.Create((IQuat)(object)val2.Quaternion((Quat)null), (IVector)(object)val3, (IVector)(object)Vector.Create(0.1850000023841858, 0.1850000023841858, 0.1850000023841858)));
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshLevelFloor_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0136;
				}
				findSunSpiritPerformManager.LevelFloor.RefreshFloor();
				findSunSpiritPerformManager.LevelFloor.RefreshOutline();
				goto end_IL_000e;
				IL_0136:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CRefreshLoading_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isOpen;

		private Awaiter<object?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				CustomPromise<object?> promise;
				Awaiter<object> val;
				if (num != 0)
				{
					promise = new CustomPromise<object>();
					if (isOpen)
					{
						LevelLoadingController.Instance.OpenLoading(ELoadingReason.FindSunSpirit, ELoadingPerform.CameraFade, "FindSunSpirit", finishCallback);
					}
					else
					{
						LevelLoadingController.Instance.CloseLoading(ELoadingReason.FindSunSpirit, "FindSunSpirit", finishCallback);
					}
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CRefreshLoading_003Ed__20>(ref val, ref this);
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
				void finishCallback()
				{
					promise.SetResult((object)null);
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
	private struct _003CRefreshModifierPerformAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isLevelConfigChange;

		public FindSunSpiritPerformManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FindSunSpiritPerformManager findSunSpiritPerformManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02f4;
				}
				FindSunSpiritModel instance = FindSunSpiritModel.Instance;
				FindSunSpiritLevelConfig levelConfig = instance.LevelConfig;
				FindSunSpiritLevelPlay levelPlay = instance.LevelPlay;
				if (isLevelConfigChange)
				{
					string modifyPrefabPath = findSunSpiritPerformManager.ModifyPrefabPath;
					Rotator levelRotator = instance.LevelRotator;
					List<FindSunSpiritModifier> modifierList = levelConfig.ModifierList;
					int count = modifierList.Count;
					int gridIndex = modifierList[levelPlay.SelectedModifierIndex].GridIndex;
					Dictionary<int, FindSunSpiritLevelModifier> dictionary = new Dictionary<int, FindSunSpiritLevelModifier>();
					List<int> list = new List<int>();
					Vector val2 = Vector.Create();
					List<UniTask> list2 = new List<UniTask>();
					for (int i = 0; i < count; i++)
					{
						int gridIndex2 = modifierList[i].GridIndex;
						if (!findSunSpiritPerformManager.GridIndexToModifierMap.TryGetValue(gridIndex2, out FindSunSpiritLevelModifier value))
						{
							list.Add(i);
							continue;
						}
						findSunSpiritPerformManager.GetModifierLocation(gridIndex2, val2);
						list2.Add(value.RefreshAsync(modifyPrefabPath, gridIndex2 == gridIndex, val2, levelRotator));
						dictionary[gridIndex2] = value;
						findSunSpiritPerformManager.GridIndexToModifierMap.Remove(gridIndex2);
					}
					Dictionary<int, FindSunSpiritLevelModifier>.ValueCollection.Enumerator enumerator = findSunSpiritPerformManager.GridIndexToModifierMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FindSunSpiritLevelModifier current = enumerator.Current;
							if (list.Count <= 0)
							{
								current.Clear();
								continue;
							}
							int index = list[list.Count - 1];
							list.RemoveAt(list.Count - 1);
							int gridIndex3 = modifierList[index].GridIndex;
							findSunSpiritPerformManager.GetModifierLocation(gridIndex3, val2);
							list2.Add(current.RefreshAsync(modifyPrefabPath, gridIndex3 == gridIndex, val2, levelRotator));
							dictionary[gridIndex3] = current;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<int>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							int current2 = enumerator2.Current;
							int gridIndex4 = modifierList[current2].GridIndex;
							FindSunSpiritLevelModifier findSunSpiritLevelModifier = new FindSunSpiritLevelModifier();
							findSunSpiritPerformManager.GetModifierLocation(gridIndex4, val2);
							list2.Add(findSunSpiritLevelModifier.RefreshAsync(modifyPrefabPath, gridIndex4 == gridIndex, val2, levelRotator));
							dictionary[gridIndex4] = findSunSpiritLevelModifier;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					findSunSpiritPerformManager.GridIndexToModifierMap = dictionary;
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshModifierPerformAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_02f4;
				}
				int gridIndex5 = levelConfig.ModifierList[levelPlay.SelectedModifierIndex].GridIndex;
				Dictionary<int, FindSunSpiritLevelModifier>.Enumerator enumerator3 = findSunSpiritPerformManager.GridIndexToModifierMap.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						KeyValuePair<int, FindSunSpiritLevelModifier> current3 = enumerator3.Current;
						int key = current3.Key;
						current3.Value.ResetState(key == gridIndex5);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				goto end_IL_000e;
				IL_02f4:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CRefreshPerformAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool withLoading;

		public FindSunSpiritPerformManager _003C_003E4__this;

		public bool isLevelConfigChange;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FindSunSpiritPerformManager findSunSpiritPerformManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (withLoading)
					{
						val2 = findSunSpiritPerformManager.RefreshLoading(isOpen: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPerformAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_008c;
					}
					goto IL_0093;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016d;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d1;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022f;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_022f:
					val.GetResult();
					if (withLoading)
					{
						val2 = findSunSpiritPerformManager.RefreshLoading(isOpen: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPerformAsync_003Ed__19>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0109:
					val.GetResult();
					val2 = findSunSpiritPerformManager.RefreshModifierPerformAsync(isLevelConfigChange);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPerformAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_016d;
					IL_008c:
					val.GetResult();
					goto IL_0093;
					IL_0093:
					findSunSpiritPerformManager.StopSunSpiritEndMontage();
					if (findSunSpiritPerformManager.ShootEffect == null)
					{
						findSunSpiritPerformManager.ShootEffect = new FindSunSpiritShootEffect();
					}
					findSunSpiritPerformManager.InitConfig();
					val2 = findSunSpiritPerformManager.RefreshLevelFloor();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPerformAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0109;
					IL_016d:
					val.GetResult();
					findSunSpiritPerformManager.RefreshGuideLine();
					val2 = findSunSpiritPerformManager.WaitSunSpiritEntity();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPerformAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_01d1;
					IL_01d1:
					val.GetResult();
					val2 = findSunSpiritPerformManager.RefreshSunSpirit();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPerformAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_022f;
				}
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CRefreshSunSpirit_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FindSunSpiritPerformManager _003C_003E4__this;

		private Awaiter<object?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FindSunSpiritPerformManager findSunSpiritPerformManager = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02aa;
				}
				FindSunSpiritModel instance = FindSunSpiritModel.Instance;
				FindSunSpiritLevelConfig levelConfig = instance.LevelConfig;
				Rotator levelRotator = instance.LevelRotator;
				List<EntityHandle> sunSpiritEntityHandleList = findSunSpiritPerformManager.SunSpiritEntityHandleList;
				findSunSpiritPerformManager.StartGridIndexToSunSpiritMap.Clear();
				SunSpiritActionManager sunSpiritActionManager = findSunSpiritPerformManager.ActionManager;
				bool flag = false;
				if (sunSpiritActionManager == null)
				{
					flag = true;
					sunSpiritActionManager = (findSunSpiritPerformManager.ActionManager = new SunSpiritActionManager());
					BP_FindSunSpiritGlobalConfig_C globalConfig = FindSunSpiritModel.Instance.GlobalConfig;
					if (globalConfig != null && ((UnrealObject)globalConfig).IsValid())
					{
						sunSpiritActionManager.InitByConfig(globalConfig);
					}
				}
				sunSpiritActionManager.Interrupt();
				List<ISunSpiritMoveParams> list = new List<ISunSpiritMoveParams>();
				int num2 = 0;
				List<int>.Enumerator enumerator = levelConfig.SunSpiritStartGridIndices.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						EntityHandle entityHandle = sunSpiritEntityHandleList[num2];
						if (entityHandle.IsInit)
						{
							WorldEntity entity = entityHandle.Entity;
							BaseActorComponent component = ((Entity)entity).GetComponent<BaseActorComponent>();
							float scaledHalfHeight = component.ScaledHalfHeight;
							Vector val2 = Vector.Create();
							findSunSpiritPerformManager.GetSunSpiritLocation(current, scaledHalfHeight, val2);
							if (flag)
							{
								Transform transform = Transform.Create((ITransform)(object)component.Owner.D_GetTransform());
								BaseMoveComponent component2 = ((Entity)entity).GetComponent<BaseMoveComponent>();
								int disableMoveHandle = ((component2 != null) ? ((EntityComponent)component2).Disable("虚影找日灵固定位置") : 0);
								UeMovementTickManageComponent component3 = ((Entity)entity).GetComponent<UeMovementTickManageComponent>();
								int disableMoveTickHandle = ((component3 != null) ? ((EntityComponent)component3).Disable("虚影找日灵固定位置") : 0);
								findSunSpiritPerformManager.SunSpiritOriginInfoList.Add(new SunSpiritOriginInfo
								{
									EntityHandle = entityHandle,
									Transform = transform,
									DisableMoveHandle = disableMoveHandle,
									DisableMoveTickHandle = disableMoveTickHandle
								});
								list.Add(new SunSpiritMoveParams
								{
									MoveTarget = entityHandle,
									PerformType = ESunSpiritMovePerformType.Jump,
									TargetLocation = val2,
									TargetRotator = levelRotator
								});
							}
							else
							{
								component.SetActorLocationAndRotation(val2.ToUeVector(false), levelRotator.ToUeRotator(), "RefreshSunSpirit");
							}
							findSunSpiritPerformManager.StartGridIndexToSunSpiritMap[current] = entityHandle;
							num2++;
							continue;
						}
						Log.Instance.Error((ELogModule)107, (ELogAuthor)49, "虚影找日灵初始化获取实体失败", default(ReadOnlySpan<(string, object)>));
						goto end_IL_000e;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (list.Count > 0)
				{
					CustomPromise<object?> promise = new CustomPromise<object>();
					sunSpiritActionManager.ExecuteSunSpiritMove(list, () =>
					{
						promise.SetResult((object)null);
					});
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CRefreshSunSpirit_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_02aa;
				}
				goto end_IL_000e;
				IL_02aa:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CWaitSunSpiritEntity_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FindSunSpiritPerformManager _003C_003E4__this;

		private Awaiter<object?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				}
				FindSunSpiritPerformManager findSunSpiritPerformManager = _003C_003E4__this;
				IFindSunSpirit config = FindSunSpiritModel.Instance.Config;
				if (config != null)
				{
					CustomPromise<object?> promise = new CustomPromise<object>();
					List<int> pbDataIdList = config.SunSpiritEntityIds;
					WaitEntityTask.CreateWithPbDataId("虚影找日灵", pbDataIdList, (bool? result) =>
					{
						if (result != true)
						{
							Log.Instance.Error((ELogModule)107, (ELogAuthor)49, "虚影找日灵，等待日灵实体失败", new ReadOnlySpan<(string, object)>(("pbDataIdList", (object)pbDataIdList)));
						}
						foreach (int sunSpiritEntityId in config.SunSpiritEntityIds)
						{
							EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(sunSpiritEntityId);
							if (entityByPbDataId == null)
							{
								Log.Instance.Error((ELogModule)107, (ELogAuthor)49, "虚影找日灵，找不到日灵实体", new ReadOnlySpan<(string, object)>(("pbDataId", (object)sunSpiritEntityId)));
								return;
							}
							findSunSpiritPerformManager.SunSpiritEntityHandleList.Add(entityByPbDataId);
						}
						promise.SetResult((object)null);
					});
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CWaitSunSpiritEntity_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00d5;
				}
				goto end_IL_0007;
				IL_00d5:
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

	private const float NIAGARA_SCALE_SIZE = 0.185f;

	private bool IsGlobalInit;

	private string LevelFloorPath = "";

	private string ModifyPrefabPath = "";

	private string SuccessGuideLinePath = "";

	private string FailGuideLinePath = "";

	private int GuideLineDuration;

	private int LevelFloorGridSize;

	private int TriggerDuration;

	private FindSunSpiritLevelFloor? LevelFloor;

	private Dictionary<int, FindSunSpiritLevelModifier> GridIndexToModifierMap = new Dictionary<int, FindSunSpiritLevelModifier>();

	private readonly Dictionary<int, FindSunSpiritGuideLine> StartGridIndexToGuideLineMap = new Dictionary<int, FindSunSpiritGuideLine>();

	private FindSunSpiritShootEffect? ShootEffect;

	public List<EntityHandle> SunSpiritEntityHandleList = new List<EntityHandle>();

	private SunSpiritActionManager? ActionManager;

	private readonly List<ISunSpiritOriginInfo> SunSpiritOriginInfoList = new List<ISunSpiritOriginInfo>();

	private readonly Dictionary<int, EntityHandle> StartGridIndexToSunSpiritMap = new Dictionary<int, EntityHandle>();

	private readonly HashSet<int> FinishStartGridIndexSet = new HashSet<int>();

	private readonly List<Vector> TempVectorList = new List<Vector>();

	[AsyncStateMachine(typeof(_003CRefreshPerformAsync_003Ed__19))]
	public UniTask RefreshPerformAsync(bool isLevelConfigChange, bool withLoading)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPerformAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isLevelConfigChange = isLevelConfigChange;
		obj.withLoading = withLoading;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPerformAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshLoading_003Ed__20))]
	private UniTask RefreshLoading(bool isOpen)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLoading_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isOpen = isOpen;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLoading_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopSunSpiritEndMontage()
	{
		SunSpiritActionManager actionManager = ActionManager;
		if (actionManager == null)
		{
			FinishStartGridIndexSet.Clear();
			return;
		}
		foreach (int item in FinishStartGridIndexSet)
		{
			if (StartGridIndexToSunSpiritMap.TryGetValue(item, out EntityHandle value) && value != null && value.IsInit)
			{
				actionManager.ExecuteSunSpiritStopEndMontage(value);
			}
		}
		FinishStartGridIndexSet.Clear();
	}

	private void InitConfig()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (IsGlobalInit)
		{
			return;
		}
		BP_FindSunSpiritGlobalConfig_C globalConfig = FindSunSpiritModel.Instance.GlobalConfig;
		if (globalConfig != null && ((UnrealObject)globalConfig).IsValid())
		{
			IsGlobalInit = true;
			GuideLineDuration = globalConfig.导航线持续时间;
			SuccessGuideLinePath = ((FSoftObjectPtr)globalConfig.成功导航线特效).ToAssetPathName();
			FailGuideLinePath = ((FSoftObjectPtr)globalConfig.失败导航线特效).ToAssetPathName();
			LevelFloorGridSize = globalConfig.关卡地板单位大小;
			TriggerDuration = globalConfig.扩散触发持续时间;
			LevelFloorPath = ((FSoftObjectPtr)globalConfig.关卡地板Niagara).ToAssetPathName();
			FSoftObjectPath 扩散装置路径 = globalConfig.扩散装置路径;
			ShootEffect?.InitConfig(((FSoftObjectPtr)globalConfig.射击轨迹特效).ToAssetPathName(), ((FSoftObjectPtr)globalConfig.射击终点特效).ToAssetPathName());
			if (ObjectUtils.SoftObjectPathIsValid(扩散装置路径))
			{
				ModifyPrefabPath = ((object)扩散装置路径.AssetPathName/*cast due to constrained. prefix*/).ToString();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshLevelFloor_003Ed__23))]
	private UniTask RefreshLevelFloor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshLevelFloor_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshLevelFloor_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitSunSpiritEntity_003Ed__24))]
	private UniTask WaitSunSpiritEntity()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitSunSpiritEntity_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitSunSpiritEntity_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSunSpirit_003Ed__25))]
	private UniTask RefreshSunSpirit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSunSpirit_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSunSpirit_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshModifierPerformAsync_003Ed__26))]
	private UniTask RefreshModifierPerformAsync(bool isLevelConfigChange)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshModifierPerformAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isLevelConfigChange = isLevelConfigChange;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshModifierPerformAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshGuideLine()
	{
		FindSunSpiritModel instance = FindSunSpiritModel.Instance;
		FindSunSpiritLevelConfig levelConfig = instance.LevelConfig;
		Quat levelQuat = instance.LevelQuat;
		Vector val = Vector.Create();
		Transform val2 = Transform.Create();
		foreach (int sunSpiritStartGridIndex in levelConfig.SunSpiritStartGridIndices)
		{
			if (!StartGridIndexToGuideLineMap.TryGetValue(sunSpiritStartGridIndex, out FindSunSpiritGuideLine value))
			{
				value = new FindSunSpiritGuideLine();
				StartGridIndexToGuideLineMap[sunSpiritStartGridIndex] = value;
				GetGridLocation(sunSpiritStartGridIndex, 0f, 0f, val);
				val2.SetLocation((IVector)(object)val);
				val2.SetRotation((IQuat)(object)levelQuat);
				val2.SetScale3D((IVector)(object)Vector.OneVectorProxy);
				value.Init(val2);
			}
		}
	}

	public void SelectModifier(int releaseGridIndex, int selectGridIndex)
	{
		if (GridIndexToModifierMap.TryGetValue(releaseGridIndex, out FindSunSpiritLevelModifier value))
		{
			value.UpdateSelect(isSelected: false);
		}
		if (GridIndexToModifierMap.TryGetValue(selectGridIndex, out FindSunSpiritLevelModifier value2))
		{
			value2.UpdateSelect(isSelected: true);
		}
		LevelFloor?.RefreshOutline();
	}

	public void TriggerModifier(int gridIndex)
	{
		if (GridIndexToModifierMap.TryGetValue(gridIndex, out FindSunSpiritLevelModifier value))
		{
			value.Trigger(TriggerDuration);
		}
		Vector val = null;
		if (TempVectorList.Count > 0)
		{
			val = TempVectorList[0];
		}
		else
		{
			val = Vector.Create();
			TempVectorList.Add(val);
		}
		GetModifierLocation(gridIndex, val);
		ShootEffect?.SpawnEffect(val);
		LevelFloor?.RefreshFloor();
	}

	public void ShowGuideLine(List<int> path, bool isReachEnd)
	{
		int key = path[0];
		if (!StartGridIndexToGuideLineMap.TryGetValue(key, out FindSunSpiritGuideLine value))
		{
			return;
		}
		int levelWidth = FindSunSpiritModel.Instance.LevelConfig.LevelWidth;
		int count = TempVectorList.Count;
		List<Vector> list = new List<Vector>();
		int num = path.Count - 1;
		for (int i = 0; i <= num; i++)
		{
			int num2 = path[i];
			int num3 = ((i == num) ? num2 : path[i + 1]);
			Vector val = null;
			if (i < count)
			{
				val = TempVectorList[i];
			}
			else
			{
				val = Vector.Create();
				TempVectorList.Add(val);
			}
			float horizontalOffsetScale = 0f;
			float verticalOffsetScale = 0f;
			int num4 = num3 - num2;
			if (num4 > levelWidth)
			{
				verticalOffsetScale = 0.25f;
			}
			else if (num4 < 0 && Math.Abs(num4) > levelWidth - 1)
			{
				horizontalOffsetScale = 0.5f;
			}
			GetGridLocation(num2, horizontalOffsetScale, verticalOffsetScale, val);
			list.Add(val);
		}
		value.SpawnGuideLine(isReachEnd ? SuccessGuideLinePath : FailGuideLinePath, list.ToArray(), GuideLineDuration);
	}

	[AsyncStateMachine(typeof(_003CPlaySunSpiritPerformAsync_003Ed__31))]
	public UniTask PlaySunSpiritPerformAsync(List<List<int>>? successPaths)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySunSpiritPerformAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.successPaths = successPaths;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySunSpiritPerformAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPerform(bool revertSunSpirit)
	{
		if (revertSunSpirit)
		{
			StopSunSpiritEndMontage();
		}
		LevelFloor?.ClearFloor();
		LevelFloor = null;
		ActionManager?.Clear();
		ActionManager = null;
		if (!revertSunSpirit)
		{
			foreach (ISunSpiritOriginInfo sunSpiritOriginInfo in SunSpiritOriginInfoList)
			{
				EntityHandle entityHandle = sunSpiritOriginInfo.EntityHandle;
				if (entityHandle.Valid)
				{
					WorldEntity? entity = entityHandle.Entity;
					BaseMoveComponent component = ((Entity)entity).GetComponent<BaseMoveComponent>();
					if (component != null)
					{
						((EntityComponent)component).Enable((int?)sunSpiritOriginInfo.DisableMoveHandle, "虚影找日灵固定位置");
					}
					UeMovementTickManageComponent component2 = ((Entity)entity).GetComponent<UeMovementTickManageComponent>();
					if (component2 != null)
					{
						((EntityComponent)component2).Enable((int?)sunSpiritOriginInfo.DisableMoveTickHandle, "虚影找日灵固定位置");
					}
				}
			}
		}
		foreach (FindSunSpiritGuideLine value in StartGridIndexToGuideLineMap.Values)
		{
			value.Clear();
		}
		foreach (FindSunSpiritLevelModifier value2 in GridIndexToModifierMap.Values)
		{
			value2.Clear();
		}
		GridIndexToModifierMap.Clear();
		StartGridIndexToGuideLineMap.Clear();
		StartGridIndexToSunSpiritMap.Clear();
		FinishStartGridIndexSet.Clear();
		SunSpiritOriginInfoList.Clear();
	}

	private void GetSunSpiritLocation(int gridIndex, float halfHeight, Vector outVector)
	{
		int levelFloorGridSize = LevelFloorGridSize;
		FindSunSpiritModel instance = FindSunSpiritModel.Instance;
		int levelWidth = instance.LevelConfig.LevelWidth;
		int num = gridIndex % levelWidth;
		int num2 = (int)Math.Floor((float)gridIndex / (float)levelWidth);
		outVector.Set((double)(num * levelFloorGridSize), 0.0, (double)((float)(num2 * levelFloorGridSize - levelFloorGridSize / 2) + halfHeight));
		instance.LevelQuat.RotateVector(outVector, outVector);
		outVector.AdditionEqual(instance.LevelPosition);
	}

	private void GetModifierLocation(int gridIndex, Vector outVector)
	{
		int levelFloorGridSize = LevelFloorGridSize;
		FindSunSpiritModel instance = FindSunSpiritModel.Instance;
		int levelWidth = instance.LevelConfig.LevelWidth;
		int num = gridIndex % levelWidth;
		int num2 = (int)Math.Floor((float)gridIndex / (float)levelWidth);
		outVector.Set((double)(num * levelFloorGridSize), (double)levelFloorGridSize, (double)(num2 * levelFloorGridSize));
		instance.LevelQuat.RotateVector(outVector, outVector);
		outVector.AdditionEqual(instance.LevelPosition);
	}

	private void GetGridLocation(int gridIndex, float horizontalOffsetScale, float verticalOffsetScale, Vector outVector)
	{
		int levelFloorGridSize = LevelFloorGridSize;
		FindSunSpiritModel instance = FindSunSpiritModel.Instance;
		int levelWidth = instance.LevelConfig.LevelWidth;
		float num = (float)(gridIndex % levelWidth) + horizontalOffsetScale;
		float num2 = (float)(int)Math.Floor((float)gridIndex / (float)levelWidth) + verticalOffsetScale;
		outVector.Set((double)(num * (float)levelFloorGridSize), 0.0, (double)(num2 * (float)levelFloorGridSize));
		instance.LevelQuat.RotateVector(outVector, outVector);
		outVector.AdditionEqual(instance.LevelPosition);
	}
}
