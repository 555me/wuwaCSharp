using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightAttrDetailView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponent
	{
		public const int ItemCaption = 0;

		public const int LayoutAttrInfo = 1;

		public const int LayoutTab = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightAttrDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightAttrDetailView motorFightAttrDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorFightAttrDetailView.CaptionItem = new PopupCaptionItem(motorFightAttrDetailView.GetItem(0));
					motorFightAttrDetailView.CaptionItem.SetCloseCallBack(motorFightAttrDetailView.OnCloseBtnClick);
					motorFightAttrDetailView.TabLayout = new GenericLayout<MotorFightAttrTabItem, EMotorFightAttrShowType>((UUILayoutBase)(object)motorFightAttrDetailView.GetHorizontalLayout(2), motorFightAttrDetailView.CreateTabItem);
					motorFightAttrDetailView.AttrLayout = new GenericLayout<MotorFightDetailAttrItem, MotorFightDetailAttrDetailData>((UUILayoutBase)(object)motorFightAttrDetailView.GetVerticalLayout(1), motorFightAttrDetailView.CreateAttrItem);
					List<UniTask> list = new List<UniTask> { motorFightAttrDetailView.TabLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<EMotorFightAttrShowType>(new EMotorFightAttrShowType[3]
					{
						EMotorFightAttrShowType.MainGun,
						EMotorFightAttrShowType.Wingman,
						EMotorFightAttrShowType.Common
					})) };
					List<MotorFightDetailAttrDetailData> attrInfoByType = motorFightAttrDetailView.GetAttrInfoByType(EMotorFightAttrShowType.MainGun);
					list.Add(motorFightAttrDetailView.AttrLayout.RefreshByDataAsync(attrInfoByType));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				motorFightAttrDetailView.TabLayout.SelectGridProxy(0);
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

	private readonly Dictionary<EMotorFightAttrShowType, List<MotorFightDetailAttrDetailData>> AttrInfoMap = new Dictionary<EMotorFightAttrShowType, List<MotorFightDetailAttrDetailData>>();

	private List<MotorFightAttrShow> AllAttrInfo = new List<MotorFightAttrShow>();

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<MotorFightAttrTabItem, EMotorFightAttrShowType>? TabLayout;

	private GenericLayout<MotorFightDetailAttrItem, MotorFightDetailAttrDetailData>? AttrLayout;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<MotorFightDetailAttrDetailData> GetAttrInfoByType(EMotorFightAttrShowType type)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (AttrInfoMap.TryGetValue(type, out List<MotorFightDetailAttrDetailData> value))
		{
			return value;
		}
		if (AllAttrInfo.Count == 0)
		{
			AllAttrInfo = new List<MotorFightAttrShow>(MotorFightConfig.Instance.GetMotorFightAttrShow());
		}
		List<MotorFightDetailAttrDetailData> list = new List<MotorFightDetailAttrDetailData>();
		foreach (MotorFightAttrShow item2 in AllAttrInfo)
		{
			MotorFightAttrShow current = item2;
			if ((type == EMotorFightAttrShowType.MainGun && current.ShowInMainGun) || (type == EMotorFightAttrShowType.Wingman && current.ShowInWingman) || (type == EMotorFightAttrShowType.Common && current.ShowInCommon))
			{
				MotorFightDetailAttrDetailData item = new MotorFightDetailAttrDetailData
				{
					Type = type,
					Config = current
				};
				list.Add(item);
			}
		}
		AttrInfoMap[type] = list;
		return list;
	}

	private void OnTabClickCallBack(EMotorFightAttrShowType type)
	{
		TabLayout.SelectGridProxyByKey(type);
		List<MotorFightDetailAttrDetailData> attrInfoByType = GetAttrInfoByType(type);
		AttrLayout?.RefreshByData(attrInfoByType);
	}

	private MotorFightAttrTabItem CreateTabItem()
	{
		return new MotorFightAttrTabItem
		{
			OnToggleClickCallBack = OnTabClickCallBack
		};
	}

	private MotorFightDetailAttrItem CreateAttrItem()
	{
		return new MotorFightDetailAttrItem();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
