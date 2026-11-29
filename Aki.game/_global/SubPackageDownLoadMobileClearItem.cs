using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SubPackageDownLoadMobileClearItem : GridProxyAbstract<ISubPackageDownLoadMobileClearData>
{
	private class ESubPackageDownLoadMobileClearItem
	{
		public const int TitleItem = 0;

		public const int InfoLayout = 1;

		public const int InfoItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SubPackageDownLoadMobileClearItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SubPackageDownLoadMobileClearItem subPackageDownLoadMobileClearItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					subPackageDownLoadMobileClearItem.TitleItem = new SubPackageDownLoadMobileClearTitleItem();
					list.Add(subPackageDownLoadMobileClearItem.TitleItem.CreateByActorAsync(((UActorComponent)subPackageDownLoadMobileClearItem.GetItem(0)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				subPackageDownLoadMobileClearItem.TitleItem.OnClickHelpBtnCallBack = subPackageDownLoadMobileClearItem.OnClickHelpBtnCallBack;
				subPackageDownLoadMobileClearItem.InfoItemLayout = new GenericLayout<SubPackageDownLoadMobileClearInfoItem, ISubPackageDownLoadMobileClearInfoItemData>((UUILayoutBase)(object)subPackageDownLoadMobileClearItem.GetVerticalLayout(1), subPackageDownLoadMobileClearItem.InitInfoItem);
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

	public Action<int, UUIItem>? OnClickHelpBtnCallBack;

	public Action<int?, bool, EToggleState, string?>? OnClickToggleCallBack;

	private SubPackageDownLoadMobileClearTitleItem? TitleItem;

	private GenericLayout<SubPackageDownLoadMobileClearInfoItem, ISubPackageDownLoadMobileClearInfoItemData>? InfoItemLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private SubPackageDownLoadMobileClearInfoItem InitInfoItem()
	{
		return new SubPackageDownLoadMobileClearInfoItem
		{
			OnClickToggleCallBack = OnClickToggleCallBack
		};
	}

	public override void Refresh(ISubPackageDownLoadMobileClearData data, bool isSelected, int gridIndex)
	{
		TitleItem?.RefreshItem(data.TitleId);
		TitleItem?.SetUiActive(visibility: true);
		List<ISubPackageDownLoadMobileClearInfoItemData> list = new List<ISubPackageDownLoadMobileClearInfoItemData>();
		if (data.TitleId == 3)
		{
			ISubPackageDownLoadMobileClearInfoItemData item = new SubPackageDownLoadMobileClearInfoItemData
			{
				Type = ESubPackageDownLoadPackageType.OptionalPlot,
				HaveVideoCanClear = data.HaveVideoCanClear
			};
			list.Add(item);
		}
		else if (data.TitleId == 2)
		{
			foreach (int item4 in data.SceneIdList ?? new List<int>())
			{
				ISubPackageDownLoadMobileClearInfoItemData item2 = new SubPackageDownLoadMobileClearInfoItemData
				{
					Type = ESubPackageDownLoadPackageType.OptionalScene,
					SceneId = item4
				};
				list.Add(item2);
			}
		}
		else if (data.TitleId == 5)
		{
			foreach (string item5 in data.VoiceLanguageCodeList ?? new List<string>())
			{
				ISubPackageDownLoadMobileClearInfoItemData item3 = new SubPackageDownLoadMobileClearInfoItemData
				{
					Type = ESubPackageDownLoadPackageType.Voice,
					VoiceLanguageCode = item5
				};
				list.Add(item3);
			}
		}
		InfoItemLayout?.RefreshByData(list);
	}
}
