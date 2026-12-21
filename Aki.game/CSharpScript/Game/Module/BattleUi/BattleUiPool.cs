using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiPool
{
	private class PreLoadConfig : IPreLoad
	{
		public string ResourceId { get; init; } = string.Empty;

		public int PreloadCount { get; init; }

		public int PreloadCountForLowMemory { get; init; }
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleUiPool _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiPool battleUiPool = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (battleUiPool.Inited)
				{
					result = true;
				}
				else
				{
					battleUiPool.LowMemoryDevice = Info.Instance.IsLowMemoryDevice;
					if (battleUiPool.InitRoot())
					{
						val = battleUiPool.PreloadAllActor().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInit_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_0094;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0094:
				val.GetResult();
				battleUiPool.Inited = true;
				result = true;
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
	private struct _003CLoadActor_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public BattleUiPool _003C_003E4__this;

		public string path;

		public USceneComponent parentItem;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiPool battleUiPool = _003C_003E4__this;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (!battleUiPool.ActorMap.TryGetValue(path, out BattleUiPoolElement value))
				{
					val = battleUiPool.UiPrefabLoadModule.LoadPrefabAsync(path, battleUiPool.PoolRoot, "BattleUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadActor_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				result = battleUiPool.GetActorFromPoolElement(value, parentItem);
				goto end_IL_000e;
				IL_00aa:
				AActor result2 = val.GetResult();
				if (result2 == null || !((UnrealObject)result2).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "加载Actor失败", new ReadOnlySpan<(string, object)>(("", (object)path)));
					result = null;
				}
				else
				{
					if (battleUiPool.ActorMap.TryGetValue(path, out value))
					{
						ActorSystem.Instance.Put("BattleUiPool.LoadActor", result2, (TClearFunction)null);
					}
					else
					{
						value = new BattleUiPoolElement();
						battleUiPool.ActorMap[path] = value;
						value.ActorList = new List<AActor>(1) { result2 };
						value.Actor = result2;
					}
					result = battleUiPool.GetActorFromPoolElement(value, parentItem);
				}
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
	private struct _003CLoadActorNoCache_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public BattleUiPool _003C_003E4__this;

		public string path;

		public UUIItem parentItem;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiPool battleUiPool = _003C_003E4__this;
			AActor result2;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = battleUiPool.UiPrefabLoadModule.LoadPrefabAsync(path, parentItem, "BattleUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadActorNoCache_003Ed__36>(ref val, ref this);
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
				if (result == null || !((UnrealObject)result).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "加载Actor失败", new ReadOnlySpan<(string, object)>(("", (object)path)));
					result2 = null;
				}
				else
				{
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CLoadSingleActorByPath_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<AActor> _003C_003Et__builder;

		public BattleUiPool _003C_003E4__this;

		public string path;

		public UUIItem parentItem;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiPool battleUiPool = _003C_003E4__this;
			AActor result;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b9;
				}
				if (!battleUiPool.SingleActorMap.TryGetValue(path, out AActor value))
				{
					val = battleUiPool.UiPrefabLoadModule.LoadPrefabAsync(path, parentItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadSingleActorByPath_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_00b9;
				}
				value.K2_AttachRootComponentTo((USceneComponent)(object)parentItem, default(FName), (EAttachLocation)0, true);
				result = value;
				goto end_IL_000e;
				IL_00b9:
				value = val.GetResult();
				if (value == null || !((UnrealObject)value).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "加载Actor失败", new ReadOnlySpan<(string, object)>(("", (object)path)));
					result = null;
				}
				else
				{
					battleUiPool.SingleActorMap[path] = value;
					result = value;
				}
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
	private struct _003CPreloadActor_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IPreLoad config;

		public BattleUiPool _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiPool battleUiPool = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(config.ResourceId);
					val = battleUiPool.UiPrefabLoadModule.LoadPrefabAsync(resourcePath, parentItem, "BattleUi").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CPreloadActor_003Ed__20>(ref val, ref this);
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
				if (result == null || !((UnrealObject)result).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "预加载Actor失败", new ReadOnlySpan<(string, object)>(("resourceId", (object)config.ResourceId)));
					result2 = false;
				}
				else
				{
					USceneComponent rootComponent = result.RootComponent;
					((UUIItem)((rootComponent is UUIItem) ? rootComponent : null)).SetUIActive(false);
					BattleUiPoolElement battleUiPoolElement = new BattleUiPoolElement
					{
						ExistMulti = (config.PreloadCount > 0)
					};
					List<AActor> list = new List<AActor> { result };
					int num2 = config.PreloadCount;
					if (battleUiPool.LowMemoryDevice && config.PreloadCountForLowMemory > 0)
					{
						num2 = config.PreloadCountForLowMemory;
					}
					for (int i = 0; i < num2; i++)
					{
						AActor item = LguiUtil.Instance.DuplicateActor(result, (USceneComponent?)(object)parentItem);
						list.Add(item);
					}
					battleUiPoolElement.ActorList = list;
					battleUiPoolElement.Actor = result;
					battleUiPool.ActorMap[config.ResourceId] = battleUiPoolElement;
					result2 = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CPreloadAllActor_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleUiPool _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiPool battleUiPool = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					List<IPreLoad>.Enumerator enumerator = headStateConfigList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IPreLoad current = enumerator.Current;
							list.Add(battleUiPool.PreloadActor(current, battleUiPool.WorldRoot));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					list.Add(battleUiPool.PreloadActor(battleUiPool.bossHeadStateConfig, battleUiPool.PoolRoot));
					list.Add(battleUiPool.PreloadActor(battleUiPool.damageViewConfig, battleUiPool.DamageViewRoot));
					list.Add(battleUiPool.PreloadActor(battleUiPool.buffItemConfig, battleUiPool.UiRoot));
					list.Add(battleUiPool.PreloadActor(battleUiPool.environmentItemConfig, battleUiPool.UiRoot));
					list.Add(battleUiPool.PreloadActor(battleUiPool.weaknessItemConfig, battleUiPool.UiRoot));
					list.Add(battleUiPool.PreloadActor(battleUiPool.quickHackBuffItemConfig, battleUiPool.UiRoot));
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CPreloadAllActor_003Ed__19>(ref val, ref this);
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
				result = true;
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
	private struct _003CPreloadSingleActorByPath_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleUiPool _003C_003E4__this;

		public string path;

		public UUIItem parentItem;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiPool battleUiPool = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = battleUiPool.LoadSingleActorByPath(path, parentItem).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CPreloadSingleActorByPath_003Ed__42>(ref val, ref this);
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
				if (result != null)
				{
					battleUiPool.RecycleSingleActor(result);
				}
				result2 = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	[StaticVariableRuleIgnore]
	private static readonly List<IPreLoad> headStateConfigList;

	private readonly PreLoadConfig bossHeadStateConfig = new PreLoadConfig
	{
		ResourceId = "UiItem_BossState_Prefab",
		PreloadCount = 0
	};

	private readonly PreLoadConfig damageViewConfig = new PreLoadConfig
	{
		ResourceId = "UiItem_DamageView_Prefab",
		PreloadCount = 31,
		PreloadCountForLowMemory = 21
	};

	private readonly PreLoadConfig buffItemConfig = new PreLoadConfig
	{
		ResourceId = "UiItem_BuffItem_Prefab",
		PreloadCount = 30,
		PreloadCountForLowMemory = 5
	};

	private readonly PreLoadConfig environmentItemConfig = new PreLoadConfig
	{
		ResourceId = "UiItem_BuffEnvironmentItem_Prefab",
		PreloadCount = 5
	};

	private readonly PreLoadConfig weaknessItemConfig = new PreLoadConfig
	{
		ResourceId = "UiItem_FightBossConcertoState",
		PreloadCount = 5
	};

	private readonly PreLoadConfig quickHackBuffItemConfig = new PreLoadConfig
	{
		ResourceId = "UiItem_QuickHack_BuffItem__Prefab",
		PreloadCount = 5
	};

	private readonly Dictionary<string, BattleUiPoolElement> ActorMap = new Dictionary<string, BattleUiPoolElement>();

	private readonly Dictionary<string, AActor> SingleActorMap = new Dictionary<string, AActor>();

	private readonly UiPrefabLoadModule UiPrefabLoadModule = new UiPrefabLoadModule();

	private bool Inited;

	private bool LowMemoryDevice;

	private UUIItem? WorldRoot;

	private UUIItem? PoolRoot;

	private UUIItem? UiRoot;

	private UUIItem? DamageViewRoot;

	[AsyncStateMachine(typeof(_003CInit_003Ed__17))]
	public UniTask<bool> Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool InitRoot()
	{
		UUIItem worldSpaceUiRootItem = UiLayer.Instance.WorldSpaceUiRootItem;
		if (worldSpaceUiRootItem == null || !((UnrealObject)worldSpaceUiRootItem).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "WorldSpaceUiRootItem为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		WorldRoot = worldSpaceUiRootItem;
		UUIItem layerRootUiItem = UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pool);
		if (layerRootUiItem == null || !((UnrealObject)layerRootUiItem).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "PoolRoot为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		PoolRoot = layerRootUiItem;
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (uiRootItem == null || !((UnrealObject)uiRootItem).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "UiRootItem为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		UiRoot = uiRootItem;
		DamageViewRoot = UiLayer.Instance.GetBattleViewUnit(0);
		return true;
	}

	[AsyncStateMachine(typeof(_003CPreloadAllActor_003Ed__19))]
	private UniTask<bool> PreloadAllActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadAllActor_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadAllActor_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadActor_003Ed__20))]
	private UniTask<bool> PreloadActor(IPreLoad config, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadActor_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadActor_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AActor? GetActor(string resourceId, USceneComponent parent, bool setParent)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (!ActorMap.TryGetValue(resourceId, out BattleUiPoolElement value) || value.ActorList == null || value.ActorList.Count == 0)
		{
			return null;
		}
		if (!value.ExistMulti)
		{
			AActor val = default;
			if (!ListExtensions.TryPop<AActor>((IList<AActor>)value.ActorList, ref val) || val == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "BattleUiPool重复获取单一预制体", new ReadOnlySpan<(string, object)>(("resourceId", (object)resourceId)));
				return null;
			}
			if (setParent)
			{
				val.K2_AttachRootComponentTo(parent, default(FName), (EAttachLocation)0, true);
			}
			return val;
		}
		if (value.ActorList.Count > 1)
		{
			AActor val2 = ListExtensions.Pop<AActor>((IList<AActor>)value.ActorList);
			if (val2 != null && ((UnrealObject)val2).IsValid())
			{
				if (setParent)
				{
					val2.K2_AttachRootComponentTo(parent, default(FName), (EAttachLocation)0, true);
				}
				return val2;
			}
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)97, "BattleUiPool:Actor已无效", new ReadOnlySpan<(string, object)>(("resourceId", (object)resourceId)));
		}
		return LguiUtil.Instance.DuplicateActor(value.ActorList[0], parent);
	}

	public bool RecycleActor(string resourceId, AActor actor, bool resetParent = false)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!ActorMap.TryGetValue(resourceId, out BattleUiPoolElement value))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "BattleUiPool没有缓存该预制体", new ReadOnlySpan<(string, object)>(("resourceId", (object)resourceId)));
			return false;
		}
		USceneComponent rootComponent = actor.RootComponent;
		((UUIItem)((rootComponent is UUIItem) ? rootComponent : null)).SetUIActive(false);
		if (resetParent)
		{
			actor.K2_AttachRootComponentTo((USceneComponent)(object)PoolRoot, default(FName), (EAttachLocation)0, true);
		}
		if (!value.ExistMulti)
		{
			if (value.Actor != actor)
			{
				if (((UnrealObject)actor).IsValid())
				{
					ULGUIBPLibrary.DestroyActorWithHierarchy(actor, true);
				}
				return false;
			}
			if (value.ActorList.Count != 0)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "BattleUiPool重复Recycle单一预制体", new ReadOnlySpan<(string, object)>(("resourceId", (object)resourceId)));
				return false;
			}
			value.ActorList.Add(actor);
			return true;
		}
		value.ActorList.Add(actor);
		return true;
	}

	public AActor? GetSrcActor(string resourceId)
	{
		if (!ActorMap.TryGetValue(resourceId, out BattleUiPoolElement value) || value.Actor == null)
		{
			return null;
		}
		return value.Actor;
	}

	public AActor? GetHeadStateView(string resourceId)
	{
		return GetActor(resourceId, (USceneComponent)(object)WorldRoot, setParent: false);
	}

	public bool RecycleHeadStateView(string resourceId, AActor actor, bool resetParent = false)
	{
		if (!Inited)
		{
			return true;
		}
		return RecycleActor(resourceId, actor, resetParent);
	}

	public AActor? GetDamageView()
	{
		return GetActor(damageViewConfig.ResourceId, (USceneComponent)(object)DamageViewRoot, setParent: false);
	}

	public bool RecycleDamageView(AActor actor)
	{
		if (!Inited)
		{
			ActorSystem.Instance.Put("BattleUiPool.RecycleDamageView", actor, (TClearFunction)null);
			return true;
		}
		return RecycleActor(damageViewConfig.ResourceId, actor);
	}

	public AActor? GetBuffItem(USceneComponent parentItem)
	{
		return GetActor(buffItemConfig.ResourceId, parentItem, setParent: true);
	}

	public bool RecycleBuffItem(AActor actor)
	{
		if (!Inited)
		{
			ActorSystem.Instance.Put("BattleUiPool.RecycleBuffItem", actor, (TClearFunction)null);
			return true;
		}
		return RecycleActor(buffItemConfig.ResourceId, actor, resetParent: true);
	}

	public AActor? GetQuickHackBuffItem(USceneComponent parentItem)
	{
		return GetActor(quickHackBuffItemConfig.ResourceId, parentItem, setParent: true);
	}

	public bool RecycleQuickHackBuffItem(AActor actor)
	{
		if (!Inited)
		{
			ActorSystem.Instance.Put("BattleUiPool.RecycleQuickHackBuffItem", actor, (TClearFunction)null);
			return true;
		}
		return RecycleActor(quickHackBuffItemConfig.ResourceId, actor, resetParent: true);
	}

	public AActor? GetEnvironmentItem(USceneComponent parentItem)
	{
		return GetActor(environmentItemConfig.ResourceId, parentItem, setParent: true);
	}

	public bool RecycleEnvironmentItem(AActor actor)
	{
		if (!Inited)
		{
			ActorSystem.Instance.Put("BattleUiPool.RecycleEnvironmentItem", actor, (TClearFunction)null);
			return true;
		}
		return RecycleActor(environmentItemConfig.ResourceId, actor, resetParent: true);
	}

	public AActor? GetWeaknessItem(USceneComponent parentItem)
	{
		return GetActor(weaknessItemConfig.ResourceId, parentItem, setParent: true);
	}

	public bool RecycleWeaknessItem(AActor actor)
	{
		if (!Inited)
		{
			ActorSystem.Instance.Put("BattleUiPool.RecycleWeaknessItem", actor, (TClearFunction)null);
			return true;
		}
		return RecycleActor(weaknessItemConfig.ResourceId, actor, resetParent: true);
	}

	[AsyncStateMachine(typeof(_003CLoadActorNoCache_003Ed__36))]
	public UniTask<AActor?> LoadActorNoCache(string path, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadActorNoCache_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadActorNoCache_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadActor_003Ed__37))]
	public UniTask<AActor?> LoadActor(string path, USceneComponent parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadActor_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadActor_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private AActor GetActorFromPoolElement(BattleUiPoolElement poolElement, USceneComponent parentItem)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		AActor val = default;
		if (ListExtensions.TryPop<AActor>((IList<AActor>)poolElement.ActorList, ref val))
		{
			val.K2_AttachRootComponentTo(parentItem, default(FName), (EAttachLocation)0, true);
			return val;
		}
		return LguiUtil.Instance.DuplicateActor(poolElement.Actor, parentItem);
	}

	public bool RecycleActorByPath(string path, AActor actor, bool resetParent = false)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!Inited)
		{
			return true;
		}
		if (!ActorMap.TryGetValue(path, out BattleUiPoolElement value))
		{
			ActorSystem.Instance.Put("BattleUiPool.RecycleActorByPath", actor, (TClearFunction)null);
			return true;
		}
		value.ActorList.Add(actor);
		USceneComponent rootComponent = actor.RootComponent;
		((UUIItem)((rootComponent is UUIItem) ? rootComponent : null)).SetUIActive(false);
		if (resetParent)
		{
			actor.K2_AttachRootComponentTo((USceneComponent)(object)PoolRoot, default(FName), (EAttachLocation)0, true);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CLoadSingleActorByPath_003Ed__40))]
	public UniTask<AActor?> LoadSingleActorByPath(string path, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSingleActorByPath_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<AActor>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSingleActorByPath_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool RecycleSingleActor(AActor actor, bool resetParent = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!Inited)
		{
			return true;
		}
		USceneComponent rootComponent = actor.RootComponent;
		((UUIItem)((rootComponent is UUIItem) ? rootComponent : null)).SetUIActive(false);
		if (resetParent)
		{
			actor.K2_AttachRootComponentTo((USceneComponent)(object)PoolRoot, default(FName), (EAttachLocation)0, true);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CPreloadSingleActorByPath_003Ed__42))]
	public UniTask<bool> PreloadSingleActorByPath(string path, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadSingleActorByPath_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadSingleActorByPath_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		UiPrefabLoadModule.Clear();
		foreach (BattleUiPoolElement value in ActorMap.Values)
		{
			value.Clear();
		}
		ActorMap.Clear();
		foreach (AActor value2 in SingleActorMap.Values)
		{
			ActorSystem.Instance.Put("BattleUiPool.Clear", value2, (TClearFunction)null);
		}
		SingleActorMap.Clear();
		Inited = false;
		WorldRoot = null;
		PoolRoot = null;
		UiRoot = null;
	}

	static BattleUiPool()
	{
		int num = 5;
		List<IPreLoad> list = new List<IPreLoad>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<IPreLoad> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = new PreLoadConfig
		{
			ResourceId = "UiItem_LittleMonsterState_Prefab",
			PreloadCount = 7
		};
		num2++;
		span[num2] = new PreLoadConfig
		{
			ResourceId = "UiItem_MingsutiState_Prefab",
			PreloadCount = 1
		};
		num2++;
		span[num2] = new PreLoadConfig
		{
			ResourceId = "UiItem_GuardianState_Prefab",
			PreloadCount = 1
		};
		num2++;
		span[num2] = new PreLoadConfig
		{
			ResourceId = "UiItem_EliteMonsterState_Prefab",
			PreloadCount = 4
		};
		num2++;
		span[num2] = new PreLoadConfig
		{
			ResourceId = "UiItem_DestructionState_Prefab",
			PreloadCount = 1
		};
		headStateConfigList = list;
	}
}
