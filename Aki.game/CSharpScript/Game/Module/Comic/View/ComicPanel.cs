using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Comic.View;

public class ComicPanel : UiPanelBase
{
	private static class EComDefine
	{
		public const int ContentRootItem = 0;

		public const int NextPageButton = 1;

		public const int SkipButton = 2;

		public const int NextPageItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComicPanel _003C_003E4__this;

		private Awaiter<AActor[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Expected Obj, but got Unknown
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComicPanel comicPanel = _003C_003E4__this;
			try
			{
				Awaiter<AActor[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0141;
				}
				IComicPanelOpenParam comicPanelOpenParam = (IComicPanelOpenParam)comicPanel.OpenParam;
				comicPanel.ComicConfigId = comicPanelOpenParam.ComicConfigId;
				comicPanel.OnSkip = comicPanelOpenParam.OnSkip;
				comicPanel.OnComplete = comicPanelOpenParam.OnComplete;
				Nullable comicDisplayConfig = ComicConfig.Instance.GetComicDisplayConfig(comicPanel.ComicConfigId);
				if (comicDisplayConfig.HasValue)
				{
					List<UniTask<AActor>> list = new List<UniTask<AActor>>();
					ComicDisplayConfig value = comicDisplayConfig.Value;
					Span<int> prefabListBytes = value.GetPrefabListBytes();
					for (int i = 0; i < prefabListBytes.Length; i++)
					{
						int id = prefabListBytes[i];
						Nullable comicPrefabConfig = ComicConfig.Instance.GetComicPrefabConfig(id);
						if (comicPrefabConfig.HasValue)
						{
							LguiUtil instance = LguiUtil.Instance;
							ComicPrefabConfig value2 = comicPrefabConfig.Value;
							list.Add(instance.LoadPrefabByAsync(value2.Path, comicPanel.GetItem(0), null, (EResourceLoadPriority)100));
						}
					}
					val = UniTask.WhenAll<AActor>((IEnumerable<UniTask<AActor>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor[]>, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0141;
				}
				goto end_IL_000e;
				IL_0141:
				AActor[] result = val.GetResult();
				foreach (AActor val2 in result)
				{
					comicPanel.ItemList.Add((UUIItem)val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())));
				}
				comicPanel.CurPageIndex = 0;
				comicPanel.ItemList[comicPanel.CurPageIndex].SetUIActive(true);
				for (int j = 1; j < comicPanel.ItemList.Count; j++)
				{
					comicPanel.ItemList[j].SetUIActive(false);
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

	private int ComicConfigId;

	private int CurPageIndex;

	private readonly List<UUIItem> ItemList = new List<UUIItem>();

	private Action? OnSkip;

	private Action? OnComplete;

	public Action? NextPageDelegate;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnNextPageButtonClick));
		num++;
		span2[num] = (2, new Action(OnSkipButtonClick));
		BtnBindInfo = list2;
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

	public void NextPage()
	{
		if (CurPageIndex + 1 < ItemList.Count)
		{
			ItemList[CurPageIndex].SetUIActive(false);
			CurPageIndex++;
			ItemList[CurPageIndex].SetUIActive(true);
		}
	}

	public void Skip()
	{
		OnSkip?.Invoke();
	}

	public void Complete()
	{
		OnComplete?.Invoke();
	}

	private void OnNextPageButtonClick()
	{
		if (CurPageIndex + 1 >= ItemList.Count)
		{
			Complete();
		}
		else
		{
			NextPageDelegate?.Invoke();
		}
	}

	private void OnSkipButtonClick()
	{
		Skip();
	}
}
