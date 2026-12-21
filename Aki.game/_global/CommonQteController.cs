using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.Qte.View;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Controller(0)]
public class CommonQteController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseViewSafe_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EUiViewName viewName;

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
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = UiManager.Instance.CloseViewAsync(viewName).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseViewSafe_003Ed__75>(ref val, ref this);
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
				catch
				{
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
	private struct _003CCreateItemSafe_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteItemBase item;

		public string itemName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = item.CreateByResourceIdAsync(itemName);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemSafe_003Ed__77>(ref val2, ref this);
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
				catch
				{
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
	private struct _003COpenViewSafe_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public EUiViewName viewName;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int? result;
			try
			{
				try
				{
					Awaiter<int?> val;
					if (num != 0)
					{
						val = UiManager.Instance.OpenViewAsync(viewName).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenViewSafe_003Ed__76>(ref val, ref this);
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
				catch
				{
					result = null;
				}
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
	private struct _003CPreloadQteRes_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IReadOnlyList<int> qteIdList;

		public CommonQteController _003C_003E4__this;

		public int preloadHandleId;

		public bool isGroupQte;

		private Dictionary<int, string> _003CitemNameMap_003E5__2;

		private List<EUiViewName> _003CviewNameList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int?[]> _003C_003Eu__2;

		private Awaiter<bool[]> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_060d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0612: Unknown result type (might be due to invalid IL or missing references)
			//IL_061a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_046f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0492: Unknown result type (might be due to invalid IL or missing references)
			//IL_0494: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0585: Unknown result type (might be due to invalid IL or missing references)
			//IL_058a: Unknown result type (might be due to invalid IL or missing references)
			//IL_058e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0443: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteController commonQteController = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val4;
				Awaiter val2;
				Awaiter<int?[]> val3;
				Awaiter<bool[]> val;
				List<UniTask<int?>> list2;
				List<EUiViewName>.Enumerator enumerator2;
				int?[] result2;
				List<UniTask> list3;
				Dictionary<int, string>.Enumerator enumerator3;
				Log instance2;
				_003C_003Ey__InlineArray2<(string, object)> buffer2;
				List<UniTask<bool>> list4;
				IEnumerator<int> enumerator;
				switch (num)
				{
				default:
					if (qteIdList.Count == 0)
					{
						result = true;
					}
					else
					{
						if (commonQteController.Context == null || preloadHandleId == commonQteController.Context.HandleId)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("HandleId", commonQteController.Context?.HandleId);
							buffer[1] = ("qteIdList", qteIdList);
							instance.Info((ELogModule)200, (ELogAuthor)68, "通用Qte预加载开始", (ReadOnlySpan<(string, object)>)buffer);
							commonQteController.IsPreloadingQte = true;
							HashSet<EUiViewName> hashSet = new HashSet<EUiViewName>();
							_003CitemNameMap_003E5__2 = new Dictionary<int, string>();
							enumerator = qteIdList.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									EUiViewName? eUiViewName = CommonQteModel.Instance?.GetCommonQteViewName(current);
									string value = null;
									if (!eUiViewName.HasValue)
									{
										value = CommonQteModel.Instance?.GetCommonQteItemName(current);
									}
									if (eUiViewName.HasValue && !isGroupQte)
									{
										hashSet.Add(eUiViewName.Value);
									}
									else if (!string.IsNullOrEmpty(value))
									{
										_003CitemNameMap_003E5__2[current] = value;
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
							_003CviewNameList_003E5__3 = new List<EUiViewName>(hashSet);
							List<UniTask> list = new List<UniTask>();
							enumerator2 = _003CviewNameList_003E5__3.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									EUiViewName current2 = enumerator2.Current;
									if (UiManager.Instance.IsViewOpen(current2) || UiManager.Instance.IsViewHide(current2))
									{
										list.Add(commonQteController.CloseViewSafe(current2));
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
							val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
							val2 = val4.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadQteRes_003Ed__67>(ref val2, ref this);
								return;
							}
							goto IL_0271;
						}
						result = false;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0271;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031f;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04c9;
				case 3:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0271:
					val2.GetResult();
					list2 = new List<UniTask<int?>>();
					enumerator2 = _003CviewNameList_003E5__3.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							EUiViewName current3 = enumerator2.Current;
							list2.Add(commonQteController.OpenViewSafe(current3));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val3 = UniTask.WhenAll<int?>((IEnumerable<UniTask<int?>>)list2).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?[]>, _003CPreloadQteRes_003Ed__67>(ref val3, ref this);
						return;
					}
					goto IL_031f;
					IL_031f:
					result2 = val3.GetResult();
					for (int i = 0; i < result2.Length; i++)
					{
						EUiViewName key = _003CviewNameList_003E5__3[i];
						int? num2 = result2[i];
						if (num2.HasValue)
						{
							commonQteController.CommonQteViewMap[key] = UiManager.Instance.GetView(num2.Value) as CommonQteViewBase;
						}
					}
					list3 = new List<UniTask>();
					enumerator3 = _003CitemNameMap_003E5__2.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							KeyValuePair<int, string> current4 = enumerator3.Current;
							int key2 = current4.Key;
							string value2 = current4.Value;
							CommonQteItemBase commonQteItemBase = CommonQteModel.Instance?.CreateCommonQteItem(value2);
							if (commonQteItemBase == null)
							{
								continue;
							}
							if (commonQteController.CommonQteItemMap.TryGetValue(key2, out CommonQteItemBase value3))
							{
								commonQteController.CommonQteItemMap.Remove(key2);
								commonQteController.CommonQteItemMapDebug?.Remove(key2);
								if (!value3.IsDestroyOrDestroying && !value3.WaitToDestroy && !value3.IsPendingDestroy)
								{
									value3.Destroy();
								}
							}
							commonQteItemBase.SetPreloadQte(key2);
							commonQteController.CommonQteItemMap[key2] = commonQteItemBase;
							list3.Add(commonQteController.CreateItemSafe(commonQteItemBase, value2));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val4 = UniTask.WhenAll((IEnumerable<UniTask>)list3);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadQteRes_003Ed__67>(ref val2, ref this);
						return;
					}
					goto IL_04c9;
					IL_04c9:
					val2.GetResult();
					instance2 = Log.Instance;
					buffer2 = default;
					buffer2[0] = ("HandleId", commonQteController.Context?.HandleId);
					buffer2[1] = ("qteIdList", qteIdList);
					instance2.Info((ELogModule)200, (ELogAuthor)68, "通用Qte预加载界面完成", (ReadOnlySpan<(string, object)>)buffer2);
					list4 = new List<UniTask<bool>>();
					enumerator = qteIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current5 = enumerator.Current;
							List<UniTask<bool>>.Enumerator enumerator4 = CommonQteModel.Instance.LoadQteResource(current5).GetEnumerator();
							try
							{
								while (enumerator4.MoveNext())
								{
									UniTask<bool> current6 = enumerator4.Current;
									list4.Add(current6);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
								}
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
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list4).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CPreloadQteRes_003Ed__67>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("HandleId", commonQteController.Context?.HandleId);
				buffer3[1] = ("qteIdList", qteIdList);
				instance3.Info((ELogModule)200, (ELogAuthor)68, "通用Qte预加载全部完成", (ReadOnlySpan<(string, object)>)buffer3);
				commonQteController.IsPreloadingQte = false;
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemNameMap_003E5__2 = null;
				_003CviewNameList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemNameMap_003E5__2 = null;
			_003CviewNameList_003E5__3 = null;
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

	private const int EXTRA_EXPIRED_TIME = 5000;

	private const int MAX_EXPIRED_TIME = 60000;

	private CommonQteContextBase? Context;

	private bool IsInQteInternal;

	private bool IsHideAllBattleUi;

	private List<int>? HideBattleUiChildren;

	private TimerHandle? ExpiredTimer;

	private bool IsPreloadingQte;

	private readonly Dictionary<EUiViewName, CommonQteViewBase?> CommonQteViewMap = new Dictionary<EUiViewName, CommonQteViewBase>();

	private readonly Dictionary<int, CommonQteItemBase> CommonQteItemMap = new Dictionary<int, CommonQteItemBase>();

	private EUiViewName? FightInputBlockViewName;

	private EUiViewName? ShowMouseCursorName;

	private bool IsSetQteTimeDilation;

	private EQteScreenEffectType ScreenEffectType;

	private EffectScreenPlayData_C? ScreenEffect;

	private int ScreenEffectHandle = -1;

	private TimerHandle? ScreenEffectTimer;

	private UMatineeCameraShake? CameraShake;

	private TimerHandle? CameraShakeTimer;

	public Dictionary<EUiViewName, CommonQteViewBase?>? CommonQteViewMapDebug;

	public Dictionary<int, CommonQteItemBase>? CommonQteItemMapDebug;

	private bool IsSelfTriggeringTimeDilation;

	private readonly HashSet<int> TempHideCursorQteSet = new HashSet<int> { 9035003, 9035004, 9035011, 9035012, 9035013, 9035017, 9035018 };

	private static CommonQteController? _Instance;

	public CommonQteContextBase? ContextProp => Context;

	public static CommonQteController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ClearAll();
		return true;
	}

	private void OnTeleportComplete(TeleportContext? _)
	{
		if (!IsInQte())
		{
			return;
		}
		CommonQteContextBase? context = Context;
		if (context != null && context.IsActive())
		{
			CommonQteContextBase? context2 = Context;
			if (context2 != null && context2.IsPending())
			{
				SetQteTimeDilation(Context.Config.BaseConfig.TimeDilation);
			}
		}
	}

	public void RecoverTimeDilationAfterTeleport()
	{
		if (!IsInQte())
		{
			return;
		}
		CommonQteContextBase? context = Context;
		if (context != null && context.IsActive())
		{
			CommonQteContextBase? context2 = Context;
			if (context2 != null && context2.IsPending())
			{
				SetQteTimeDilation(Context.Config.BaseConfig.TimeDilation);
			}
		}
	}

	private void ClearAll()
	{
		if (IsInQte())
		{
			ResetQteTimeDilation();
		}
		ClearQte();
	}

	public CommonQteContextBase? StartQte(int qteId, TCommonQteCallback? onSuccess = null, TCommonQteCallback? onFail = null, EQteSource source = EQteSource.Battle, IQteExtraParams? extraParams = null)
	{
		string value = null;
		if (IsInQte())
		{
			value = "当前存在执行中的Qte, 无法开始新的Qte";
		}
		else if (IsPreloadingQte)
		{
			value = "Qte预加载中, 无法开始新的Qte";
		}
		if (!string.IsNullOrEmpty(value))
		{
			return null;
		}
		CommonQteContextBase commonQteContextBase = CommonQteModel.Instance?.CreateQteContext(qteId, onSuccess, onFail, source, extraParams);
		if (commonQteContextBase == null)
		{
			return null;
		}
		if (!commonQteContextBase.VerifyConfig())
		{
			return null;
		}
		if (StartQteInternal(commonQteContextBase))
		{
			return commonQteContextBase;
		}
		return null;
	}

	private bool StartQteInternal(CommonQteContextBase context)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		CommonQteModel.Instance.SetCurrentCommonQte(context);
		int qteId = context.QteId;
		IsInQteInternal = true;
		Context = context;
		EUiViewName? viewName = CommonQteModel.Instance.GetCommonQteViewName(qteId);
		string itemName = null;
		if (!viewName.HasValue)
		{
			itemName = CommonQteModel.Instance.GetCommonQteItemName(qteId);
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PreloadQteRes(new _003C_003Ez__ReadOnlySingleElementList<int>(qteId), context.HandleId), (Action<bool>)((bool success) =>
		{
			bool flag = IsInQteInternal && Context?.HandleId == context.HandleId;
			if (!flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray8<(string, object)> buffer = default;
				buffer[0] = ("HandleId", context.HandleId);
				buffer[1] = ("CurrentQteHandleId", Context?.HandleId);
				buffer[2] = ("QteId", context.QteId);
				buffer[3] = ("CurrentQteId", Context?.QteId);
				buffer[4] = ("IsInQte", IsInQteInternal);
				buffer[5] = ("IsQteValid", flag);
				buffer[6] = ("ViewName", viewName);
				buffer[7] = ("ItemName", itemName);
				instance.Info((ELogModule)200, (ELogAuthor)68, "Qte预加载完成后, Qte已结束或已过期", (ReadOnlySpan<(string, object)>)buffer);
				if (!string.IsNullOrEmpty(itemName))
				{
					if (CommonQteItemMap.TryGetValue(qteId, out CommonQteItemBase value))
					{
						CommonQteItemBase commonQteItemBase = value;
						if (!commonQteItemBase.IsDestroyOrDestroying)
						{
							commonQteItemBase.Destroy();
						}
					}
					CommonQteItemMap.Remove(qteId);
				}
				if (viewName.HasValue)
				{
					UiManager.Instance.CloseView(viewName.Value);
					CommonQteViewMap.Remove(viewName.Value);
				}
				CommonQteModel.Instance?.ClearPreloadCache(qteId);
			}
			else
			{
				if (success)
				{
					CommonQteViewBase value3;
					if (!string.IsNullOrEmpty(itemName))
					{
						if (CommonQteItemMap.TryGetValue(qteId, out CommonQteItemBase value2))
						{
							context.Resource = CommonQteModel.Instance?.GetQteResource(qteId);
							context.UiActor = value2.GetRootActor();
							value2.SetQteContext(context);
							CommonQteItemMap.Remove(qteId);
							return;
						}
					}
					else if (viewName.HasValue && CommonQteViewMap.TryGetValue(viewName.Value, out value3) && value3 != null)
					{
						context.Resource = CommonQteModel.Instance.GetQteResource(qteId);
						value3.SetQteContext(context);
						CommonQteViewMap.Remove(viewName.Value);
						return;
					}
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("HandleId", context.HandleId);
				buffer2[1] = ("QteId", context.QteId);
				buffer2[2] = ("ViewName", viewName);
				buffer2[3] = ("ItemName", itemName);
				buffer2[4] = ("Success", success);
				instance2.Info((ELogModule)200, (ELogAuthor)68, "Qte加载失败, 停止当前Qte", (ReadOnlySpan<(string, object)>)buffer2);
				OnQteEnd();
			}
		})));
		SCommonQte config = context.Config;
		if ((UnrealScriptStructProxy)(object)config != (UnrealScriptStructProxy)null)
		{
			if (config.ExtraConfig.IsBlockFightInput)
			{
				AddFightInputBlock(EUiViewName.CommonQteView);
			}
			PlayQteAudio(config.AudioConfig.AudioEventStart);
			AddExtraEffect(config.ExtraConfig);
			SetQteTimeDilation(config.BaseConfig.TimeDilation);
		}
		if (ShouldQteShowMouse(context))
		{
			ShowMouseCursor(EUiViewName.CommonQteView);
		}
		EventSystem.Instance.Emit(EEventName.CommonQteStart, (int?)Context.HandleId);
		return true;
	}

	public CommonQteGroupContext? StartQteGroup(int qteGroupId, TCommonQteCallback? onSuccess = null, TCommonQteCallback? onFail = null, EQteSource source = EQteSource.Battle, IQteExtraParams? extraParams = null)
	{
		string value = null;
		if (IsInQte())
		{
			value = "当前存在执行中的Qte, 无法开始新的Qte";
		}
		else if (IsPreloadingQte)
		{
			value = "Qte预加载中, 无法开始新的Qte";
		}
		if (!string.IsNullOrEmpty(value))
		{
			return null;
		}
		CommonQteGroupContext commonQteGroupContext = CommonQteModel.Instance.CreateQteGroupContext(qteGroupId, onSuccess, onFail, source, extraParams);
		if (commonQteGroupContext == null)
		{
			return null;
		}
		if (StartQteGroupInternal(commonQteGroupContext))
		{
			return commonQteGroupContext;
		}
		return null;
	}

	private bool StartQteGroupInternal(CommonQteGroupContext groupContext)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, CommonQteContextBase> contextMap = groupContext.ContextMap;
		if (contextMap == null || contextMap.Count == 0)
		{
			return false;
		}
		CommonQteModel.Instance?.SetCurrentCommonQte(groupContext);
		IsInQteInternal = true;
		Context = groupContext;
		List<int> qteIdList = new List<int>(contextMap.Keys);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PreloadQteRes(qteIdList, groupContext.HandleId, isGroupQte: true), (Action<bool>)((bool success) =>
		{
			bool flag = true;
			if (success)
			{
				foreach (KeyValuePair<int, CommonQteContextBase> item in contextMap)
				{
					int key = item.Key;
					CommonQteContextBase value = item.Value;
					if (!string.IsNullOrEmpty(CommonQteModel.Instance?.GetCommonQteItemName(key)))
					{
						if (CommonQteItemMap.TryGetValue(key, out CommonQteItemBase value2))
						{
							value.Resource = CommonQteModel.Instance?.GetQteResource(key);
							value.UiActor = value2.GetRootActor();
							value2.SetQteContext(value);
							CommonQteItemMap.Remove(key);
						}
						else
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
			}
			else
			{
				flag = false;
			}
			if (!flag)
			{
				OnQteEnd();
			}
		})));
		SCommonQte config = groupContext.GetConfig();
		if ((UnrealScriptStructProxy)(object)config != (UnrealScriptStructProxy)null)
		{
			if (config.ExtraConfig.IsBlockFightInput)
			{
				AddFightInputBlock(EUiViewName.CommonQteView);
			}
			PlayQteAudio(config.AudioConfig.AudioEventStart);
			AddExtraEffect(config.ExtraConfig);
		}
		if (ShouldQteShowMouse(groupContext))
		{
			ShowMouseCursor(EUiViewName.CommonQteView);
		}
		SetQteTimeDilation(groupContext.GroupConfig.TimeDilation);
		EventSystem.Instance.Emit(EEventName.CommonQteStart, (int?)Context.HandleId);
		return true;
	}

	public void SetExpiredTimer(CommonQteContextBase context)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		if (context.Source == EQteSource.Plot || context.Source == EQteSource.CG)
		{
			return;
		}
		RemoveExpiredTimer();
		float num = (context.IsPermanent ? 60000f : (context.Duration + 5000f));
		ExpiredTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (!context.IsFail())
			{
				context.QteFail();
			}
			else
			{
				OnQteEnd();
			}
		}), MathUtils.Instance.Clamp(num, 20f, 180000f), (Stat)null, (string)null, true, 1f);
	}

	public void StopQte(int qteHandle)
	{
		if (qteHandle == Context?.HandleId)
		{
			OnQteEnd();
		}
	}

	public void StopCurrentQte()
	{
		OnQteEnd();
	}

	public void WaitQteEnd(int qteHandle)
	{
		if (qteHandle == Context?.HandleId)
		{
			OnQteWaitEnd();
		}
	}

	private void OnQteWaitEnd()
	{
		if ((UnrealScriptStructProxy)(object)Context?.Config != (UnrealScriptStructProxy)null && Context.IsPendingSuccess())
		{
			PlayQteAudio(Context.Config.AudioConfig.AudioEventPendingSuccess);
		}
	}

	private bool ShouldQteShowMouse(CommonQteContextBase? context)
	{
		if (context == null)
		{
			return true;
		}
		if (!TempHideCursorQteSet.Contains(context.QteId))
		{
			return context.ShouldShowMouseCursor();
		}
		return false;
	}

	private void OnQteEnd()
	{
		ResetQteTimeDilation();
		SCommonQte sCommonQte = Context?.GetConfig();
		if ((UnrealScriptStructProxy)(object)sCommonQte != (UnrealScriptStructProxy)null)
		{
			CommonQteContextBase? context = Context;
			if (context != null && context.IsSuccess())
			{
				PlayQteAudio(sCommonQte.AudioConfig.AudioEventSuccess);
			}
			else
			{
				CommonQteContextBase? context2 = Context;
				if (context2 != null && context2.IsFail())
				{
					PlayQteAudio(sCommonQte.AudioConfig.AudioEventFail);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.CommonQteEnd, Context?.HandleId);
		CommonQteModel.Instance?.ClearQteHandleId();
		if (Context is CommonQteGroupContext commonQteGroupContext)
		{
			Dictionary<int, CommonQteContextBase> contextMap = commonQteGroupContext.ContextMap;
			if (contextMap != null)
			{
				foreach (CommonQteContextBase value in contextMap.Values)
				{
					EventSystem.Instance.Emit(EEventName.CommonQteEnd, (int?)value.HandleId);
					CommonQteModel.Instance?.ClearQteHandleId(value.HandleId);
				}
			}
			ClearQte();
		}
		else
		{
			ClearQte(Context?.QteId);
		}
	}

	public void PauseQte(int handleId)
	{
		if (Context != null && handleId == Context.HandleId)
		{
			if (ExpiredTimer != null && !ExpiredTimer.IsPause())
			{
				ExpiredTimer.Pause();
			}
			ResetQteTimeDilation();
		}
	}

	public void ResumeQte(int handleId)
	{
		if (Context != null && handleId == Context.HandleId)
		{
			if (ExpiredTimer != null && ExpiredTimer.IsPause())
			{
				ExpiredTimer.Resume();
			}
			SetQteTimeDilation(Context.Config.BaseConfig.TimeDilation);
			ResumeFightInputBlock();
		}
	}

	public bool IsInQte()
	{
		return IsInQteInternal;
	}

	public bool IsPreloading()
	{
		return IsPreloadingQte;
	}

	public void ClearQte(int? qteId = null)
	{
		RemoveFightInputBlock();
		RemoveExtraEffect();
		RemoveExpiredTimer();
		HideMouseCursor();
		IsInQteInternal = false;
		IsPreloadingQte = false;
		IsSetQteTimeDilation = false;
		Context?.Clear();
		Context = null;
		object qteIds;
		if (!qteId.HasValue)
		{
			qteIds = null;
		}
		else
		{
			IReadOnlyList<int> readOnlyList = new _003C_003Ez__ReadOnlySingleElementList<int>(qteId.Value);
			qteIds = readOnlyList;
		}
		ClearPreloadQteRes((IReadOnlyList<int>?)qteIds);
	}

	private void RemoveExpiredTimer()
	{
		if (ExpiredTimer != null)
		{
			TimerSystem.Instance.Remove(ExpiredTimer);
		}
		ExpiredTimer = null;
	}

	public void SetQteTimeDilation(float timeDilation)
	{
		if (!IsInQte())
		{
			return;
		}
		GameModeModel instance = GameModeModel.Instance;
		if ((instance == null || !instance.IsMulti) && timeDilation != 0f)
		{
			TeleportModel instance2 = TeleportModel.Instance;
			if ((instance2 == null || !instance2.IsTeleport) && Time.Instance.TimeDilation != 0f)
			{
				SetQteTimeDilationInternal(timeDilation);
			}
		}
	}

	public void ResetQteTimeDilation()
	{
		SetQteTimeDilationInternal(1f);
	}

	public bool IsSelfTriggeringTimeDilationChange()
	{
		return IsSelfTriggeringTimeDilation;
	}

	private void SetQteTimeDilationInternal(float timeDilation)
	{
		bool flag = timeDilation != 1f;
		if ((flag || IsSetQteTimeDilation) && (!flag || !IsSetQteTimeDilation))
		{
			IsSetQteTimeDilation = flag;
			IsSelfTriggeringTimeDilation = true;
			GameModeController.Instance.SetTimeDilation(timeDilation, ETimeDilationType.CommonQte);
			IsSelfTriggeringTimeDilation = false;
		}
	}

	public void AddExtraEffect(SCommonQte_Extra config)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (config.HideAllBattleUi)
		{
			IsHideAllBattleUi = true;
			BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.PanelQte, new List<EBattleUiChild> { EBattleUiChild.PanelQTE });
			return;
		}
		IsHideAllBattleUi = false;
		int num = config.HideUIElement.Num();
		if (num > 0)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < num; i++)
			{
				list.Add(TEnumAsByte<EBattleUIChild>.op_Implicit(config.HideUIElement.Get(i)));
			}
			BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.PanelQte, ConvertToBattleUiChildren(list), bVisible: false);
			HideBattleUiChildren = list;
		}
		else
		{
			HideBattleUiChildren = null;
		}
	}

	public void RemoveExtraEffect()
	{
		if (IsHideAllBattleUi)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.PanelQte);
			IsHideAllBattleUi = false;
		}
		else
		{
			List<int> hideBattleUiChildren = HideBattleUiChildren;
			if (hideBattleUiChildren != null)
			{
				BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.PanelQte, ConvertToBattleUiChildren(hideBattleUiChildren), bVisible: true);
				HideBattleUiChildren = null;
			}
		}
		RemoveScreenEffect();
		RemoveCameraShake();
	}

	private void RemoveScreenEffect()
	{
		if (ScreenEffectTimer != null)
		{
			TimerSystem.Instance.Remove(ScreenEffectTimer);
			ScreenEffectTimer = null;
		}
		if (ScreenEffect != null)
		{
			ScreenEffectSystem.GetInstance().EndScreenEffect(ScreenEffect);
			ScreenEffect = null;
		}
		if (ScreenEffectHandle != -1)
		{
			EffectSystem.Instance.StopEffectById(ScreenEffectHandle, "[CommonQteController.RemoveScreenEffect]", immediately: true);
			ScreenEffectHandle = -1;
		}
	}

	private void RemoveCameraShake(bool immediatly = true)
	{
		if (CameraShakeTimer != null)
		{
			TimerSystem.Instance.Remove(CameraShakeTimer);
			CameraShakeTimer = null;
		}
		if (CameraShake != null)
		{
			Global.CharacterCameraManager.StopCameraShake((UCameraShakeBase)(object)CameraShake, immediatly);
			CameraShake = null;
		}
	}

	public void PlayScreenEffect()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected Obj, but got Unknown
		if (Context == null || IsPlayingScreenEffect())
		{
			return;
		}
		EffectScreenPlayData_C screenEffect = Context.Resource?.ScreenEffect1;
		if (screenEffect != null)
		{
			ScreenEffectType = EQteScreenEffectType.Type1;
			ScreenEffect = screenEffect;
			ScreenEffectSystem.GetInstance().PlayScreenEffect(screenEffect);
			if (screenEffect.Loop == 0f)
			{
				float num = (screenEffect.Start + screenEffect.End) * (float)TimeUtil.Instance.InverseMillisecond;
				ScreenEffectTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					ScreenEffectSystem.GetInstance().EndScreenEffect(screenEffect);
					ScreenEffect = null;
					ScreenEffectTimer = null;
				}), MathUtils.Instance.Clamp(num, 20f, 180000f), (Stat)null, (string)null, true, 1f);
			}
			return;
		}
		EffectModelPostProcess effectModelPostProcess = Context.Resource?.ScreenEffect2;
		if (effectModelPostProcess == null)
		{
			return;
		}
		string text = CommonQteModel.Instance?.GetQteScreenEffectPath(Context.QteId, EQteScreenEffectType.Type2);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		ScreenEffectType = EQteScreenEffectType.Type2;
		ScreenEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(Transform.Create().ToUeTransform()), text, "[CommonQteController.PlayScreenEffect]");
		if (((UEffectModelBase)effectModelPostProcess).LoopTime == 0f)
		{
			float num2 = (((UEffectModelBase)effectModelPostProcess).StartTime + ((UEffectModelBase)effectModelPostProcess).EndTime) * (float)TimeUtil.Instance.InverseMillisecond;
			ScreenEffectTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				EffectSystem.Instance.StopEffectById(ScreenEffectHandle, "[CommonQteController.ScreenEffectTimer]", immediately: true);
				ScreenEffectHandle = -1;
				ScreenEffectTimer = null;
			}), MathUtils.Instance.Clamp(num2, 20f, 180000f), (Stat)null, (string)null, true, 1f);
		}
	}

	public bool IsPlayingScreenEffect()
	{
		if (ScreenEffectType == EQteScreenEffectType.Type1)
		{
			return ScreenEffect != null;
		}
		if (ScreenEffectType == EQteScreenEffectType.Type2)
		{
			return ScreenEffectHandle != -1;
		}
		return false;
	}

	public void PlayCameraShake()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		if (Context == null || CameraShake != null)
		{
			return;
		}
		UClass val = Context.Resource?.CameraShake;
		if (val == null)
		{
			return;
		}
		CameraShake = Global.CharacterCameraManager.StartMatineeCameraShake(TSubclassOf<UMatineeCameraShake>.op_Implicit(val), 1f, (ECameraShakePlaySpace)0, default(FRotator), 1f);
		if (CameraShake != null)
		{
			float num = CameraShake.OscillatorTimeRemaining * (float)TimeUtil.Instance.InverseMillisecond;
			CameraShakeTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				Global.CharacterCameraManager.StopCameraShake((UCameraShakeBase)(object)CameraShake, false);
				CameraShake = null;
				CameraShakeTimer = null;
			}), MathUtils.Instance.Clamp(num, 20f, 180000f), (Stat)null, (string)null, true, 1f);
		}
	}

	public void PlayGamepadShake()
	{
		if (Context != null)
		{
			UKuroForceFeedbackEffect val = Context.Resource?.GamepadShake;
			if (val != null && Context.Type.HasValue)
			{
				GamepadController.Instance.TriggerGamepadShakeByQte(Context.Type.Value, val);
			}
		}
	}

	public void StopGamepadShake()
	{
		if (Context != null)
		{
			UKuroForceFeedbackEffect val = Context.Resource?.GamepadShake;
			if (val != null && Context.Type.HasValue)
			{
				GamepadController.Instance.StopQteGamepadShake(Context.Type.Value, val);
			}
		}
	}

	public void PlayExtraEffect(int qteHandle)
	{
		if (Context != null && qteHandle == Context.HandleId)
		{
			PlayScreenEffect();
			PlayCameraShake();
			PlayGamepadShake();
		}
	}

	public void StopExtraEffect(int qteHandle)
	{
		if (Context != null && qteHandle == Context.HandleId)
		{
			RemoveScreenEffect();
			RemoveCameraShake(immediatly: false);
			StopGamepadShake();
		}
	}

	public int PlayQteAudio(TSoftObjectPtr<UAkAudioEvent>? audioEvent, AActor? actor = null)
	{
		if (audioEvent == (TSoftObjectPtr<UAkAudioEvent>)null)
		{
			return 0;
		}
		string text = AudioSystem.Instance.parseAudioEventPath(((FSoftObjectPtr)audioEvent).ToAssetPathName());
		if (!string.IsNullOrEmpty(text))
		{
			if (actor != null)
			{
				return AudioSystem.Instance.PostEvent(text, actor, (Nullable)null);
			}
			return AudioSystem.Instance.PostEvent(text);
		}
		return 0;
	}

	public void SeekAudio(float position, TSoftObjectPtr<UAkAudioEvent>? audioEvent, AActor? actor = null, int? handle = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!(audioEvent == (TSoftObjectPtr<UAkAudioEvent>)null))
		{
			string text = AudioSystem.Instance.parseAudioEventPath(((FSoftObjectPtr)audioEvent).ToAssetPathName());
			if (!string.IsNullOrEmpty(text))
			{
				AudioSystem.Instance.SeekOnEvent(text, (int)position, (Nullable)new SeekOnEventArgs(actor, handle, (bool?)null));
			}
		}
	}

	public void StopQteAudio(int handle, float? blendOutTime = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (handle != 0)
		{
			ExecuteActionArgs value = new ExecuteActionArgs((int?)null, (Nullable)null, (AActor)null);
			if (blendOutTime.HasValue)
			{
				value.TransitionDuration = (int)blendOutTime.Value;
			}
			AudioSystem.Instance.ExecuteAction(handle, (EAudioActionType)0, (Nullable)value);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadQteRes_003Ed__67))]
	public UniTask<bool> PreloadQteRes(IReadOnlyList<int> qteIdList, int preloadHandleId = -1, bool isGroupQte = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadQteRes_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.qteIdList = qteIdList;
		obj.preloadHandleId = preloadHandleId;
		obj.isGroupQte = isGroupQte;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadQteRes_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPreloadQteRes(IReadOnlyList<int>? qteIds = null)
	{
		foreach (KeyValuePair<EUiViewName, CommonQteViewBase> item in CommonQteViewMap)
		{
			UiManager.Instance.CloseView(item.Key);
		}
		CommonQteViewMap.Clear();
		if (qteIds != null)
		{
			foreach (int qteId in qteIds)
			{
				if (CommonQteItemMap.TryGetValue(qteId, out CommonQteItemBase value))
				{
					if (!value.IsDestroyOrDestroying)
					{
						value.Destroy();
					}
					CommonQteItemMap.Remove(qteId);
				}
				CommonQteModel.Instance.ClearPreloadCache(qteId);
				CommonQteItemMapDebug?.Remove(qteId);
			}
		}
		else
		{
			foreach (CommonQteItemBase value2 in CommonQteItemMap.Values)
			{
				if (!value2.IsDestroyOrDestroying)
				{
					value2.Destroy();
				}
			}
			CommonQteItemMap.Clear();
			CommonQteModel.Instance.ClearPreloadCache();
			CommonQteItemMapDebug?.Clear();
		}
		CommonQteViewMapDebug?.Clear();
	}

	private void AddFightInputBlock(EUiViewName viewName)
	{
		if (!FightInputBlockViewName.HasValue)
		{
			FightInputBlockViewName = viewName;
			InputDistributeModel.Instance.AddNotAllowFightInputViewName(viewName);
			EventSystem.Instance.Emit(EEventName.OnAddNotAllowFightInputViewName);
		}
	}

	private void RemoveFightInputBlock()
	{
		if (FightInputBlockViewName.HasValue)
		{
			InputDistributeModel.Instance.RemoveNotAllowFightInputViewName(FightInputBlockViewName.Value);
			EventSystem.Instance.Emit(EEventName.OnRemoveNotAllowFightInputViewName);
			FightInputBlockViewName = null;
		}
	}

	private void ShowMouseCursor(EUiViewName viewName)
	{
		if (!ShowMouseCursorName.HasValue)
		{
			ShowMouseCursorName = viewName;
			InputManager.Instance.PauseImmersiveMouseMode(EImmersiveMouseModeReason.Qte);
			InputManager.Instance.AddDynamicShowMouseView(viewName);
		}
	}

	private void HideMouseCursor()
	{
		if (ShowMouseCursorName.HasValue)
		{
			InputManager.Instance.ResumeImmersiveMouseMode(EImmersiveMouseModeReason.Qte);
			InputManager.Instance.RemoveDynamicShowMouseView(ShowMouseCursorName.Value);
			ShowMouseCursorName = null;
		}
	}

	private void ResumeFightInputBlock()
	{
		if (FightInputBlockViewName.HasValue && !InputDistributeModel.Instance.HasNotAllowFightInputViewIsOpen(FightInputBlockViewName.Value))
		{
			InputDistributeModel.Instance.AddNotAllowFightInputViewName(FightInputBlockViewName.Value);
			EventSystem.Instance.Emit(EEventName.OnAddNotAllowFightInputViewName);
		}
	}

	private static List<EBattleUiChild> ConvertToBattleUiChildren(List<int> hideBattleUiChildren)
	{
		List<EBattleUiChild> list = new List<EBattleUiChild>(hideBattleUiChildren.Count);
		for (int i = 0; i < hideBattleUiChildren.Count; i++)
		{
			list.Add((EBattleUiChild)hideBattleUiChildren[i]);
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CCloseViewSafe_003Ed__75))]
	private UniTask CloseViewSafe(EUiViewName viewName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseViewSafe_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseViewSafe_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenViewSafe_003Ed__76))]
	private UniTask<int?> OpenViewSafe(EUiViewName viewName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewSafe_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj.viewName = viewName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewSafe_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItemSafe_003Ed__77))]
	private UniTask CreateItemSafe(CommonQteItemBase item, string itemName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemSafe_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.item = item;
		obj.itemName = itemName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemSafe_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static CommonQteController GetOrCreateInstance()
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
		_Instance = new CommonQteController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonQteController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
