using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Chronicle;
using Aki.Game.Module.MainLineProgress;
using Aki.Game.Module.VehicleSystem;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.MailBind;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Functional;

public class FunctionController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CManualOpenFunctionOpenView_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int[] functionIdList;

		public FunctionController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionController functionController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0196;
				}
				List<int> list = new List<int>();
				int[] array = functionIdList;
				foreach (int num2 in array)
				{
					Nullable functionCondition = FunctionConfig.Instance.GetFunctionCondition(num2);
					if (functionCondition.HasValue)
					{
						FunctionCondition value = functionCondition.Value;
						if (value.ShowUIType == 2)
						{
							FunctionInstance functionInstance = FunctionModel.Instance.GetFunctionInstance(num2);
							if (functionInstance == null || !functionInstance.GetIsOpen())
							{
								Log.Instance.Info((ELogModule)50, (ELogAuthor)10, "传入的id还未开启", new ReadOnlySpan<(string, object)>(("FunctionId", (object)num2)));
							}
							else if (functionInstance.GetHasManualShowUi())
							{
								Log.Instance.Info((ELogModule)50, (ELogAuthor)10, "传入的id已经手动开启过了,不允许再次开启", new ReadOnlySpan<(string, object)>(("FunctionId", (object)num2)));
							}
							else
							{
								list.Add(num2);
							}
							continue;
						}
					}
					Log.Instance.Error((ELogModule)50, (ELogAuthor)10, "传入的id表格不支持手动开启,详细查功能开启表", new ReadOnlySpan<(string, object)>(("FunctionId", (object)num2)));
				}
				if (list.Count > 0)
				{
					val = functionController.RequestFunctionShow(list.ToArray()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CManualOpenFunctionOpenView_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0196;
				}
				result = false;
				goto end_IL_000e;
				IL_0196:
				result = val.GetResult();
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
	private struct _003COpenThirdPartyMessageBox_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ESdkPrivilege privilege;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				}
				string thirdPartyUserId = PlayerInfoModel.Instance.GetThirdPartyUserId();
				if (thirdPartyUserId != null)
				{
					val = KuroSdkController.Instance.OpenMessageBox(thirdPartyUserId, (ESdkMessageBoxMode)3, (ESdkMessageBoxType)6, privilege).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenThirdPartyMessageBox_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_007e;
				}
				goto end_IL_0007;
				IL_007e:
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
	private struct _003CRequestFunctionShow_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int[] functionIdList;

		public FunctionController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected Obj, but got Unknown
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionController functionController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0134;
					}
					FuncShowRequest val2 = FuncShowRequest.Create();
					val2.FuncId.AddRange((IEnumerable<int>)functionIdList);
					val3 = Net.Instance.CallAsync((ERequestMessageId)17511, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestFunctionShow_003Ed__11>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FuncShowResponse val4 = (FuncShowResponse)val3.GetResult();
				if ((int)val4.ErrorCode == 0)
				{
					FunctionModel.Instance.RefreshInfoManualState(functionIdList);
					val = functionController.TryOpenFunctionOpenView().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestFunctionShow_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0134;
				}
				ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, 26209);
				result = false;
				goto end_IL_000e;
				IL_0134:
				result = val.GetResult();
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
	private struct _003CTryOpenFriendView_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FunctionController _003C_003E4__this;

		public FriendViewOpenParam openParam;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Invalid comparison between Unknown and I4
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionController functionController = _003C_003E4__this;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0081;
				}
				string thirdPartyUserId = PlayerInfoModel.Instance.GetThirdPartyUserId();
				if (thirdPartyUserId != null)
				{
					val = KuroSdkController.Instance.GetCommunicationRestrictedAsync(thirdPartyUserId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CTryOpenFriendView_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0081;
				}
				goto end_IL_000e;
				IL_0081:
				if ((int)val.GetResult() == 1)
				{
					Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "通信受限，拒绝申请", default(ReadOnlySpan<(string, object)>));
					functionController.OpenThirdPartyMessageBox(ESdkPrivilege.Communications);
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.FriendView, openParam);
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
	private struct _003CTryOpenFunctionOpenView_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FunctionController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionController functionController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (functionController.CheckFunctionOpenViewLimit())
				{
					CustomPromise<bool> promise = new CustomPromise<bool>();
					if (!UiManager.Instance.IsViewOpen(EUiViewName.FunctionOpenView))
					{
						UiManager.Instance.OpenView(EUiViewName.FunctionOpenView, null, (bool success, int viewId) =>
						{
							promise.SetResult(success);
						});
					}
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryOpenFunctionOpenView_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00be;
				}
				result = false;
				goto end_IL_000e;
				IL_00be:
				result = val.GetResult();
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
	private struct _003CTryOpenOnlineGame_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FunctionController _003C_003E4__this;

		private Awaiter<ESdkCommunicationRestricted> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Invalid comparison between Unknown and I4
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionController functionController = _003C_003E4__this;
			try
			{
				Awaiter<ESdkCommunicationRestricted> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				string thirdPartyAccountId = PlayerInfoModel.Instance.GetThirdPartyAccountId();
				if (thirdPartyAccountId != null)
				{
					if (KuroSdkController.Instance.CheckPrivilege(ESdkPrivilege.Multiplayer))
					{
						val = KuroSdkController.Instance.GetCommunicationRestrictedAsync(thirdPartyAccountId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ESdkCommunicationRestricted>, _003CTryOpenOnlineGame_003Ed__43>(ref val, ref this);
							return;
						}
						goto IL_00bd;
					}
					Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "多人在线权限不足，拒绝申请", default(ReadOnlySpan<(string, object)>));
					functionController.OpenThirdPartyMessageBox(ESdkPrivilege.Multiplayer);
				}
				goto end_IL_000e;
				IL_00bd:
				if ((int)val.GetResult() == 1)
				{
					Log.Instance.Info((ELogModule)44, (ELogAuthor)28, "通信受限，拒绝申请", default(ReadOnlySpan<(string, object)>));
					functionController.OpenThirdPartyMessageBox(ESdkPrivilege.Communications);
				}
				else
				{
					bool isMulti = GameModeModel.Instance.IsMulti;
					bool flag = OnlineModel.Instance.IsOnlineDisabled();
					if (!isMulti & flag)
					{
						OnlineController.Instance.ShowTipsWhenOnlineDisabled();
					}
					else
					{
						if (Info.Instance.IsXboxPlatform())
						{
							ScrollingTipsController.Instance.ShowTipsByTextId("Xbox_MultiPlatform_Tips");
						}
						UiManager.Instance.OpenView(EUiViewName.OnlineWorldHallView);
					}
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

	private bool IsInitFunctionOpenViewLimitSet;

	private readonly Dictionary<EFunctionType, Action> OpenFunctionViewMap = new Dictionary<EFunctionType, Action>();

	private readonly HashSet<string> FunctionOpenViewLimitSet = new HashSet<string>();

	private static FunctionController? _Instance;

	public static FunctionController Instance => _Instance;

	protected override bool OnInit()
	{
		OpenFunctionViewMap[EFunctionType.Role] = OpenRoleView;
		OpenFunctionViewMap[EFunctionType.Bag] = OpenBagView;
		OpenFunctionViewMap[EFunctionType.Calabash] = OpenCalabashView;
		OpenFunctionViewMap[EFunctionType.Quest] = OpenQuestView;
		OpenFunctionViewMap[EFunctionType.Mail] = OpenMailView;
		OpenFunctionViewMap[EFunctionType.TimeOfDay] = OpenTimeOfDayView;
		OpenFunctionViewMap[EFunctionType.Map] = OpenMapView;
		OpenFunctionViewMap[EFunctionType.Menu] = OpenMenuView;
		OpenFunctionViewMap[EFunctionType.FormatTeam] = () =>
		{
			FormationController.Instance.OpenFormationView();
		};
		OpenFunctionViewMap[EFunctionType.Friend] = OpenFriendView;
		OpenFunctionViewMap[EFunctionType.Shop] = OpenPayShopView;
		OpenFunctionViewMap[EFunctionType.Gacha] = OpenGachaMainView;
		OpenFunctionViewMap[EFunctionType.Tutorial] = TutorialController.Instance.OpenTutorialView;
		OpenFunctionViewMap[EFunctionType.AdventureGuide] = () =>
		{
			AdventureGuideController.Instance.OpenGuideView();
		};
		OpenFunctionViewMap[EFunctionType.ExploreTool] = OpenExploreSetView;
		OpenFunctionViewMap[EFunctionType.InfluenceReputation] = OpenInfluenceReputation;
		OpenFunctionViewMap[EFunctionType.UserFeedback] = OpenUserFeedback;
		OpenFunctionViewMap[EFunctionType.Forging] = OpenForging;
		OpenFunctionViewMap[EFunctionType.Compose] = OpenCompose;
		OpenFunctionViewMap[EFunctionType.BattlePass] = OpenBattlePass;
		OpenFunctionViewMap[EFunctionType.RoleHandBook] = OpenRoleHandBook;
		OpenFunctionViewMap[EFunctionType.HandBookSystem] = OpenHandBookSystem;
		OpenFunctionViewMap[EFunctionType.Photograph] = OpenPhotograph;
		OpenFunctionViewMap[EFunctionType.Achievement] = OpenAchievement;
		OpenFunctionViewMap[EFunctionType.Activity] = OpenActivity;
		OpenFunctionViewMap[EFunctionType.UserFeedback] = OpenCustomerService;
		OpenFunctionViewMap[EFunctionType.KuroStreet] = OpenKuroStreet;
		OpenFunctionViewMap[EFunctionType.Online] = OpenOnlineGame;
		OpenFunctionViewMap[EFunctionType.MailBind] = OpenMailBind;
		OpenFunctionViewMap[EFunctionType.GameIntroduction] = OpenGameIntroduction;
		OpenFunctionViewMap[EFunctionType.DirectTrainPro] = OpenDirectTrainPro;
		OpenFunctionViewMap[EFunctionType.HonamiStoryBackpack] = OpenHonamiStoryBackpack;
		OpenFunctionViewMap[EFunctionType.PhoneMsg] = OpenPhoneMsg;
		OpenFunctionViewMap[EFunctionType.PermanentPhantomArea] = OpenPermanentPhantomArea;
		OpenFunctionViewMap[EFunctionType.MotorDevelop] = OpenMotorcycle;
		OpenFunctionViewMap[EFunctionType.Infrastructure] = OpenInfrastructure;
		OpenFunctionViewMap[EFunctionType.VillageInfr] = OpenVillageInfr;
		OpenFunctionViewMap[EFunctionType.WeatherCentral] = OpenWeatherCentral;
		OpenFunctionViewMap[EFunctionType.SheriffAnomaly] = OpenSheriffAnomaly;
		OpenFunctionViewMap[EFunctionType.FeedbackReward] = OpenFeedbackReward;
		OpenFunctionViewMap[EFunctionType.MoonChasingMain] = OpenMoonChasingMain;
		OpenFunctionViewMap[EFunctionType.Chronicle] = OpenChronicle;
		OpenFunctionViewMap[EFunctionType.MainLineProgress] = OpenMainLineProgress;
		OpenFunctionViewMap[EFunctionType.Vehicle] = OpenVehicle;
		return true;
	}

	protected void InitFunctionOpenViewLimit()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FunctionOpenViewLimit> configList = ConfigFunctionOpenViewLimitAll.GetConfigList(true);
		if (configList != null)
		{
			int count = configList.Count;
			for (int i = 0; i < count; i++)
			{
				FunctionOpenViewLimit val = configList[i];
				FunctionOpenViewLimitSet.Add(val.ViewName);
			}
		}
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseViewFinish);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseViewFinish);
	}

	private void OnInputDistributeTagChanged(string tagName, bool tagExist)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (tagExist)
		{
			Log.Instance.Info((ELogModule)50, (ELogAuthor)38, "功能开启界面打开时InputTag限制解除", default(ReadOnlySpan<(string, object)>));
			InputDistributeModel.Instance.RemoveInputDistributeTagChangedListener("UiInputRoot", OnInputDistributeTagChanged);
			TryOpenFunctionOpenView();
		}
	}

	private void OnCharacterTagChanged(int tagId, bool tagExist)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!tagExist)
		{
			Log.Instance.Info((ELogModule)50, (ELogAuthor)38, "功能开启界面打开时Tag限制解除", new ReadOnlySpan<(string, object)>(("TagId", (object)tagId)));
			BattleUiModel.Instance.GetCurRoleData()?.GameplayTagComponent?.RemoveTagAddOrRemoveListener(tagId, OnCharacterTagChanged);
			TryOpenFunctionOpenView();
		}
	}

	[AsyncStateMachine(typeof(_003CTryOpenFunctionOpenView_003Ed__9))]
	public UniTask<bool> TryOpenFunctionOpenView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenFunctionOpenView_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenFunctionOpenView_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CManualOpenFunctionOpenView_003Ed__10))]
	public UniTask<bool> ManualOpenFunctionOpenView(params int[] functionIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CManualOpenFunctionOpenView_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.functionIdList = functionIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CManualOpenFunctionOpenView_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestFunctionShow_003Ed__11))]
	private UniTask<bool> RequestFunctionShow(int[] functionIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFunctionShow_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.functionIdList = functionIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFunctionShow_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckFunctionOpenViewLimit()
	{
		if (!FunctionModel.Instance.IsExistNewOpenFunction())
		{
			return false;
		}
		bool flag = false;
		UiViewBase uiViewBase = UiModel.Instance.NormalStack.Peek();
		if (uiViewBase == null)
		{
			return false;
		}
		if (uiViewBase.ViewInfo.Name == UiModel.Instance.MainViewName)
		{
			flag = true;
		}
		if (!flag && IsInForceCanOpenView(uiViewBase.ViewInfo.Name.ToString()))
		{
			flag = true;
		}
		if (!flag)
		{
			return false;
		}
		if (!InputDistributeModel.Instance.IsAllowUiInput())
		{
			Log.Instance.Info((ELogModule)50, (ELogAuthor)38, "功能开启界面打开时UI输入存在限制,不打开", default(ReadOnlySpan<(string, object)>));
			InputDistributeModel.Instance.AddInputDistributeTagChangedListener("UiInputRoot", OnInputDistributeTagChanged);
			return false;
		}
		bool flag2 = true;
		int[] array = new int[2]
		{
			GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"],
			GameplayTagDefine.EGameplayTagId["角色.Common.处决.处决中"]
		};
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (curRoleData != null && curRoleData.GameplayTagComponent?.HasTag(num) == true)
			{
				curRoleData?.GameplayTagComponent?.AddTagAddOrRemoveListener(num, OnCharacterTagChanged);
				Log.Instance.Info((ELogModule)50, (ELogAuthor)38, "功能开启界面打开时存在Tag限制", new ReadOnlySpan<(string, object)>(("TagId", (object)num)));
				flag2 = false;
			}
		}
		if (!flag2)
		{
			return false;
		}
		return true;
	}

	private bool IsInForceCanOpenView(string viewName)
	{
		if (!IsInitFunctionOpenViewLimitSet)
		{
			InitFunctionOpenViewLimit();
			IsInitFunctionOpenViewLimitSet = true;
		}
		return FunctionOpenViewLimitSet.Contains(viewName);
	}

	private void OnCloseViewFinish(EUiViewName viewName, int viewId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TryOpenFunctionOpenView();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27777, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			FuncOpenNotify functionOpenInfo = (FuncOpenNotify)msg;
			FunctionModel.Instance.SetFunctionOpenInfo(functionOpenInfo);
		}));
		Net.Instance.Register((ENotifyMessageId)17017, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			FuncOpenUpdateNotify functionOpenUpdateNotify = (FuncOpenUpdateNotify)msg;
			FunctionModel.Instance.UpdateFunctionOpenInfo(functionOpenUpdateNotify);
			TryOpenFunctionOpenView();
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27777);
		Net.Instance.UnRegister((ENotifyMessageId)17017);
	}

	private void OpenRoleView()
	{
		RoleController.Instance.OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			UseMainViewSort = true
		});
	}

	private void OpenBagView()
	{
		UiManager.Instance.OpenView(EUiViewName.InventoryView);
	}

	private void OpenCalabashView()
	{
		UiManager.Instance.OpenView(EUiViewName.CalabashRootView);
	}

	private void OpenQuestView()
	{
		UiManager.Instance.OpenView(EUiViewName.QuestView);
	}

	private void OpenMailView()
	{
		UiManager.Instance.OpenView(EUiViewName.MailBoxView);
	}

	private void OpenMenuView()
	{
		UiManager.Instance.OpenView(EUiViewName.MenuView);
	}

	private void OpenMapView()
	{
		WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: false);
	}

	private void OpenTimeOfDayView()
	{
		UiManager.Instance.OpenView(EUiViewName.TimeOfDaySecondView);
	}

	private void OpenFriendView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TryOpenFriendView();
	}

	[AsyncStateMachine(typeof(_003CTryOpenFriendView_003Ed__26))]
	public UniTask TryOpenFriendView(FriendViewOpenParam? openParam = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenFriendView_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.openParam = openParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenFriendView_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenThirdPartyMessageBox_003Ed__27))]
	private UniTask OpenThirdPartyMessageBox(ESdkPrivilege privilege)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenThirdPartyMessageBox_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.privilege = privilege;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenThirdPartyMessageBox_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenPayShopView()
	{
		PayShopController.Instance.OpenPayShopView();
	}

	private void OpenGachaMainView()
	{
		GachaController.Instance.OpenGachaMainView(isFunctionViewOpen: true);
	}

	private void OpenExploreSetView()
	{
		RouletteController.Instance.OpenAssemblyView();
	}

	private void OpenUserFeedback()
	{
		KuroSdkController.Instance.OpenFeedback();
	}

	private void OpenInfluenceReputation()
	{
	}

	private void OpenRoleHandBook()
	{
		UiManager.Instance.OpenView(EUiViewName.RoleHandBookSelectionView);
	}

	private void OpenHandBookSystem()
	{
		UiManager.Instance.OpenView(EUiViewName.HandBookEntranceView);
	}

	private void OpenPhotograph()
	{
		PhotographController.Instance.TryOpenPhotograph(ECameraCaptureType.NormalCamera);
	}

	private void OpenActivity()
	{
		ActivityController.Instance.OpenActivityById(0, EActivityViewOpenType.Menu);
	}

	private void OpenCustomerService()
	{
		LogController.Instance.RequestOutputDebugInfo();
		KuroSdkController.Instance.OpenCustomerService(EKuroSdkOpenCustomerServerType.Setting);
	}

	private void OpenKuroStreet()
	{
		if (MailBindModel.Instance.GetIsReward())
		{
			ChannelController.Instance.OpenKuroStreet();
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MailBindView, false);
		}
		MailBindController.Instance.RecordMailBindClick();
	}

	private void OpenMailBind()
	{
		UiManager.Instance.OpenView(EUiViewName.MailBindView, true);
		MailBindController.Instance.RecordMailBindClick();
	}

	private void OpenGameIntroduction()
	{
		ChannelController.Instance.OpenGameIntroduction();
		KuroSdkModel.Instance.SaveCurrentClickIntroductionVersion();
	}

	private void OpenDirectTrainPro()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ActivityDirectTrainHelper.TryOpenPro(isByTask: false);
	}

	private void OpenOnlineGame()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TryOpenOnlineGame();
	}

	[AsyncStateMachine(typeof(_003CTryOpenOnlineGame_003Ed__43))]
	private UniTask TryOpenOnlineGame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenOnlineGame_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenOnlineGame_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenAchievement()
	{
		AchievementController.Instance.OpenAchievementMainView();
	}

	public void OpenFunctionRelateView(EFunctionType functionType)
	{
		Action value;
		if (!FunctionModel.Instance.IsOpen((int)functionType))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
		}
		else if (OpenFunctionViewMap.TryGetValue(functionType, out value))
		{
			value();
		}
		else
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)10, "原因：查找不到对应按钮打开界面的实现方式 解决：在FunctionController.OpenFunctionViewMap注册打开界面方法", new ReadOnlySpan<(string, object)>(("功能ID", (object)functionType)));
		}
	}

	private void OpenCompose()
	{
		UiManager.Instance.OpenView(EUiViewName.ComposeCarryOnView);
	}

	private void OpenForging()
	{
		UiManager.Instance.OpenView(EUiViewName.ForgingRootView);
	}

	private void OpenBattlePass()
	{
		BattlePassController.Instance.OpenBattlePassView();
	}

	private void OpenHonamiStoryBackpack()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.OpenHonamiStoryBag());
	}

	private void OpenPhoneMsg()
	{
		PhoneMsgPanelViewData param = new PhoneMsgPanelViewData
		{
			ShortMessage = null,
			NeedShowTips = false,
			NeedForceReadAllMsg = false,
			OpenWay = EPhoneMsgOpenWay.TerminalEsc,
			ViewType = EPhoneMsgViewType.Big
		};
		UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewBig, param);
	}

	private void OpenPermanentPhantomArea()
	{
		PhantomArenaBattleController.OpenPhantomArenaMapEntrance();
	}

	private void OpenInfrastructure()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<int?>(InfrastructureController.Instance.OpenInfrastructureMainView());
	}

	private void OpenVillageInfr()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<int?>(VillageInfrController.Instance.OpenVillageInfrMainView());
	}

	private void OpenMotorcycle()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(MotorcycleDevelopController.Instance.OpenRootView());
	}

	private void OpenWeatherCentral()
	{
		WeatherController.Instance.TryOpenWeatherCentralMainView();
	}

	private void OpenSheriffAnomaly()
	{
		SheriffController.Instance.OpenSheriffMap();
	}

	private void OpenFeedbackReward()
	{
		UiManager.Instance.OpenView(EUiViewName.FeedbackRewardMainView);
	}

	private void OpenMoonChasingMain()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		MoonChasingMainViewModel data = new MoonChasingMainViewModel();
		UniTaskExtensions.Forget<bool>(MoonChasingController.Instance.OpenMainView(data));
	}

	private void OpenChronicle()
	{
		ChronicleController.Instance.OpenMainView();
	}

	private static void OpenVehicle()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		int lastAccessedVehicleFunctionId = VehicleSystemModel.Instance.LastAccessedVehicleFunctionId;
		if (lastAccessedVehicleFunctionId != 0)
		{
			UniTaskExtensions.Forget<bool>(VehicleSystemController.Instance.OpenView(lastAccessedVehicleFunctionId));
		}
	}

	private void OpenMainLineProgress()
	{
		MainLineProgressController.Instance.OpenRegionSwitchView();
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static FunctionController GetOrCreateInstance()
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
		_Instance = new FunctionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FunctionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
