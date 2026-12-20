using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class HandBookController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRoleIllustratedInfoRequest_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RoleIllustratedInfoRequest val = RoleIllustratedInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)24455, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRoleIllustratedInfoRequest_003Ed__21>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RoleIllustratedInfoResponse val3 = (RoleIllustratedInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					RoleIllustratedInfo[] array = new RoleIllustratedInfo[val3.RoleIllustratedInfos.Count];
					val3.RoleIllustratedInfos.CopyTo(array, 0);
					HandBookModel.Instance.RefreshRoleHandBookOpenTime(array);
					WeaponIllustratedInfo[] array2 = new WeaponIllustratedInfo[val3.WeaponIllustratedInfos.Count];
					val3.WeaponIllustratedInfos.CopyTo(array2, 0);
					HandBookModel.Instance.RefreshWeaponHandBookOpenTime(array2);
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
	private struct _003CSendIllustratedInfoRequest_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<EHandBookTabType> typeList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Expected Obj, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					IllustratedInfoRequest val = IllustratedInfoRequest.Create();
					val.TypeList.AddRange((IEnumerable<IllustratedType>)HandBookModel.Instance.GetServerHandBookTypeList(typeList));
					val2 = Net.Instance.CallAsync((ERequestMessageId)20418, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendIllustratedInfoRequest_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IllustratedInfoResponse val3 = (IllustratedInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					HandBookModel.Instance.ClearHandBookActiveStateMap();
					int count = val3.IllustratedClassList.Count;
					for (int i = 0; i < count; i++)
					{
						IllustratedClass val4 = val3.IllustratedClassList[i];
						IllustratedEntry[] array = new IllustratedEntry[val4.IllustratedEntryList.Count];
						val4.IllustratedEntryList.CopyTo(array, 0);
						HandBookModel.Instance.InitHandBookActiveStateMap(val4.Type, array);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendIllustratedInfoRequestAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<EHandBookTabType> typeList;

		private Awaiter<IMessage> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected Obj, but got Unknown
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016a;
					}
					IllustratedInfoRequest val2 = IllustratedInfoRequest.Create();
					val2.TypeList.AddRange((IEnumerable<IllustratedType>)HandBookModel.Instance.GetServerHandBookTypeList(typeList));
					val3 = Net.Instance.CallAsync((ERequestMessageId)20418, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendIllustratedInfoRequestAsync_003Ed__11>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IllustratedInfoResponse val4 = (IllustratedInfoResponse)val3.GetResult();
				if (val4 != null)
				{
					HandBookModel.Instance.ClearHandBookActiveStateMap();
					int count = val4.IllustratedClassList.Count;
					for (int i = 0; i < count; i++)
					{
						IllustratedClass val5 = val4.IllustratedClassList[i];
						IllustratedEntry[] array = new IllustratedEntry[val5.IllustratedEntryList.Count];
						val5.IllustratedEntryList.CopyTo(array, 0);
						HandBookModel.Instance.InitHandBookActiveStateMap(val5.Type, array);
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendIllustratedInfoRequestAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_016a;
				}
				goto end_IL_0007;
				IL_016a:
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
	private struct _003CSendIllustratedRedDotRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					IllustratedRedDotRequest val = IllustratedRedDotRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)17636, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendIllustratedRedDotRequest_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IllustratedRedDotResponse val3 = (IllustratedRedDotResponse)val2.GetResult();
				if (val3 != null)
				{
					HandBookModel.Instance.InitHandBookRedDotList((IReadOnlyList<IllustratedType>)val3.RedDotList);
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

	private int CommonEffect;

	private readonly Dictionary<EHandBookTabType, int> CollectProgressMaxMap = new Dictionary<EHandBookTabType, int>();

	private static HandBookController? _Instance;

	public static HandBookController Instance => _Instance;

	public void SetPhantomMeshShow(int id, SkeletalObserverHandle skeletalObserverHandle)
	{
	}

	public void SetWeaponMeshShow(int id, SkeletalObserverHandle observerHandle)
	{
	}

	public void SetMonsterMeshShow(int id, SkeletalObserverHandle skeletalObserverHandle)
	{
	}

	public void SetAnimalMeshShow(int id, SkeletalObserverHandle skeletalObserverHandle)
	{
	}

	public void ClearEffect()
	{
		if (CommonEffect != 0)
		{
			EffectSystem.Instance.StopEffectById(CommonEffect, "[HandBookController.ClearEffect] StopEffect", immediately: false);
			CommonEffect = 0;
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23077, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			IllustratedUnlockNotify val = (IllustratedUnlockNotify)msg;
			HandBookModel.Instance.UpdateHandBookActiveStateMap(val.Type, val.Entry);
			if (val.IsNew)
			{
				ShowUnlockTips(val.Type, val.Entry);
				if (val.Type == HandBookModel.Instance.GetServerHandBookType(EHandBookTabType.Geography))
				{
					Nullable geographyHandBookConfig = HandBookConfig.Instance.GetGeographyHandBookConfig(val.Entry.Id);
					if (geographyHandBookConfig.HasValue)
					{
						GeographyHandBook valueOrDefault = geographyHandBookConfig.GetValueOrDefault();
						if (valueOrDefault.GeographyTabType == 2)
						{
							ShowPanoramicPointUnlockTips(geographyHandBookConfig.Value);
							return;
						}
					}
					ShowGeographyPhoto(geographyHandBookConfig.Value);
				}
			}
		}));
	}

	private void ShowUnlockTips(IllustratedType type, IllustratedEntry entry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if ((int)type == 7)
		{
			PhotographHandBook value = HandBookConfig.Instance.GetPlotHandBookConfig(entry.Id).Value;
			text = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
		}
		_ = text.Length;
		_ = 0;
	}

	private void ShowGeographyPhoto(GeographyHandBook config)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		list.Add(config.Texture);
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Geography, config.Id);
		list5.Add(handBookInfo.CreateTime);
		list2.Add(ConfigMultiTextLang.GetLocalTextNew(config.Descrtption, (string)null));
		list3.Add(ConfigMultiTextLang.GetLocalTextNew(config.Name, (string)null));
		Nullable geographyTypeConfig = HandBookConfig.Instance.GetGeographyTypeConfig(config.Type);
		GeographyType value = geographyTypeConfig.Value;
		list4.Add(ConfigMultiTextLang.GetLocalTextNew(value.TypeDescription, (string)null));
		HandBookPhotoData handBookPhotoData = new HandBookPhotoData();
		handBookPhotoData.DescrtptionText = list2;
		handBookPhotoData.TypeText = list4;
		handBookPhotoData.NameText = list3;
		handBookPhotoData.HandBookType = EHandBookTabType.Geography;
		handBookPhotoData.Index = 0;
		handBookPhotoData.TextureList = list;
		handBookPhotoData.DateText = list5;
		PhotoSaveViewParam param = new PhotoSaveViewParam
		{
			ScreenShot = false,
			IsHiddenBattleView = false,
			HandBookPhotoData = handBookPhotoData,
			GachaData = null,
			ShareId = 2
		};
		UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
	}

	[AsyncStateMachine(typeof(_003CSendIllustratedRedDotRequest_003Ed__10))]
	public UniTask SendIllustratedRedDotRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSendIllustratedRedDotRequest_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendIllustratedRedDotRequest_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendIllustratedInfoRequestAsync_003Ed__11))]
	public UniTask SendIllustratedInfoRequestAsync(List<EHandBookTabType> typeList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendIllustratedInfoRequestAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.typeList = typeList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendIllustratedInfoRequestAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendIllustratedInfoRequest_003Ed__12))]
	public UniTask SendIllustratedInfoRequest(List<EHandBookTabType> typeList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendIllustratedInfoRequest_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.typeList = typeList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendIllustratedInfoRequest_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendIllustratedReadRequest(EHandBookTabType type, int id)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IllustratedReadRequest request = IllustratedReadRequest.Create();
		request.Type = HandBookModel.Instance.GetServerHandBookType(type);
		request.Id = id;
		Net.Instance.Call((ERequestMessageId)17710, (IMessage)(object)request, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			IllustratedReadResponse val = (IllustratedReadResponse)msg;
			if (val != null)
			{
				if ((int)val.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 20992, (IReadOnlyList<string>?)val.ErrorParams);
				}
				else
				{
					HandBookModel.Instance.UpdateRedDot(type, request.Id);
				}
			}
		}), 0);
	}

	public void SendIllustratedUnlockRequest(EHandBookTabType type, int id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		IllustratedUnlockRequest val = IllustratedUnlockRequest.Create();
		val.Type = HandBookModel.Instance.GetServerHandBookType(type);
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)28387, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			IllustratedUnlockResponse val2 = (IllustratedUnlockResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21961, (IReadOnlyList<string>?)val2.ErrorParams);
			}
		}), 0);
	}

	public int[] GetCollectProgress(EHandBookTabType type)
	{
		switch (type)
		{
		case EHandBookTabType.Quest:
			return HandBookModel.Instance.GetQuestCount();
		case EHandBookTabType.Role:
			return HandBookModel.Instance.GetRoleHandBookCount();
		case EHandBookTabType.Monster:
			return HandBookModel.Instance.GetMonsterCount();
		case EHandBookTabType.Weapon:
		{
			int num = HandBookModel.Instance.GetAllHandBookWeaponIdList().Length + HandBookModel.Instance.GetAllHandBookWeaponSkinIdList().Length;
			return new int[2] { num, num };
		}
		default:
		{
			int collectCount = HandBookModel.Instance.GetCollectCount(type);
			int collectProgressMax = GetCollectProgressMax(type);
			return new int[2] { collectCount, collectProgressMax };
		}
		}
	}

	public int GetCollectProgressMax(EHandBookTabType type)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (CollectProgressMaxMap.TryGetValue(type, out var value) && value != 0)
		{
			return value;
		}
		switch (type)
		{
		case EHandBookTabType.Monster:
		{
			IReadOnlyList<MonsterHandBook> obj = HandBookConfig.Instance.GetMonsterHandBookConfigList() ?? new List<MonsterHandBook>();
			value = 0;
			foreach (MonsterHandBook item in obj)
			{
				MonsterHandBook current = item;
				if (!current.IsSkin && current.OriginalFormInfoId <= 0)
				{
					value++;
				}
			}
			break;
		}
		case EHandBookTabType.Phantom:
			value = HandBookConfig.Instance.GetPhantomHandBookConfig().Count;
			break;
		case EHandBookTabType.Geography:
			value = HandBookConfig.Instance.GetAllGeographyHandBookConfig().Count;
			break;
		case EHandBookTabType.Animal:
			value = HandBookConfig.Instance.GetAnimalHandBookConfigList().Count;
			break;
		case EHandBookTabType.Item:
			value = HandBookConfig.Instance.GetItemHandBookConfigList().Count;
			break;
		case EHandBookTabType.Chip:
			value = HandBookConfig.Instance.GetAllChipHandBookConfig().Count;
			break;
		case EHandBookTabType.Noun:
			value = HandBookConfig.Instance.GetNounTypeConfigAll().Count;
			break;
		default:
			return 0;
		}
		CollectProgressMaxMap[type] = value;
		return value;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.PlayerSenseTargetEnter, (Delegate)new Action<int>(EnterLogicRange));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.PlayerSenseTargetEnter, (Delegate)new Action<int>(EnterLogicRange));
	}

	private void EnterLogicRange(int entityId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return;
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		if (component != null && (int)component.GetEntityType() == 8)
		{
			int modelId = component.GetModelId();
			if (IsAnimalLock(modelId))
			{
				SendIllustratedUnlockRequest(EHandBookTabType.Animal, modelId);
			}
		}
	}

	private bool IsAnimalLock(int modelId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable animalHandBookConfigByMeshId = HandBookConfig.Instance.GetAnimalHandBookConfigByMeshId(modelId);
		if (!animalHandBookConfigByMeshId.HasValue)
		{
			return false;
		}
		HandBookModel instance = HandBookModel.Instance;
		AnimalHandBook value = animalHandBookConfigByMeshId.Value;
		if (instance.GetHandBookInfo(EHandBookTabType.Animal, value.Id) == null)
		{
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CRoleIllustratedInfoRequest_003Ed__21))]
	public UniTask RoleIllustratedInfoRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRoleIllustratedInfoRequest_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRoleIllustratedInfoRequest_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowPanoramicPointUnlockTips(GeographyHandBook config)
	{
		PanoramicPointUnlockTipsParam param = new PanoramicPointUnlockTipsParam
		{
			ConfigId = config.Id
		};
		UiManager.Instance.OpenView(EUiViewName.PanoramicPointUnlockTipsView, param);
	}

	public static HandBookController GetOrCreateInstance()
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
		_Instance = new HandBookController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HandBookController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
