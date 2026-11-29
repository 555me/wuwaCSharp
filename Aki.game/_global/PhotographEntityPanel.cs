using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotographEntityPanel : UiPanelBase
{
	private enum EChildType
	{
		Panel,
		PanelInfoLayout,
		ItemInfo,
		PanelArea,
		PanelAreaGreen,
		TargetIcon,
		PnlTaskContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateTargetPhotoAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographEntityPanel _003C_003E4__this;

		public UUIItem parent;

		private GeographPhotoItem _003Citem_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographEntityPanel photographEntityPanel = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					photographEntityPanel.IsCreatingTargetPhoto = true;
					_003Citem_003E5__2 = new GeographPhotoItem();
				}
				try
				{
					Awaiter<bool> val;
					if ((uint)num > 1u)
					{
						if (num == 2)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01fd;
						}
						_003C_003E7__wrap3 = 0;
					}
					try
					{
						Awaiter val3;
						if (num != 0)
						{
							if (num == 1)
							{
								val = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
								goto IL_012d;
							}
							UniTask val2 = _003Citem_003E5__2.InitAsync("UiItem_PhotoTaskPhotoActivityItem", parent);
							val3 = val2.GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTargetPhotoAsync_003Ed__13>(ref val3, ref this);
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
						if (photographEntityPanel.IsTargetPhotoDisposed || photographEntityPanel.IsDestroyOrDestroying || !((UnrealObject)parent).IsValid())
						{
							val = _003Citem_003E5__2.DestroyAsync().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateTargetPhotoAsync_003Ed__13>(ref val, ref this);
								return;
							}
							goto IL_012d;
						}
						photographEntityPanel.TargetPhotoItem = _003Citem_003E5__2;
						photographEntityPanel.RefreshTargetPhoto();
						goto end_IL_0038;
						IL_012d:
						val.GetResult();
						goto end_IL_0025;
						end_IL_0038:;
					}
					catch (Exception ex)
					{
						_003C_003E7__wrap2 = ex;
						_003C_003E7__wrap3 = 1;
					}
					int num2 = _003C_003E7__wrap3;
					if (num2 == 1)
					{
						Exception ex2 = (Exception)_003C_003E7__wrap2;
						Log.Instance.ErrorWithStack((ELogModule)230, (ELogAuthor)124, "实体拍照目标预览创建失败", ex2, default(ReadOnlySpan<(string, object)>));
						val = _003Citem_003E5__2.DestroyAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateTargetPhotoAsync_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_01fd;
					}
					goto IL_0205;
					IL_01fd:
					val.GetResult();
					goto IL_0205;
					IL_0205:
					_003C_003E7__wrap2 = null;
					end_IL_0025:;
				}
				finally
				{
					if (num < 0)
					{
						photographEntityPanel.IsCreatingTargetPhoto = false;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private GenericLayoutNew<EntityInfoItem>? InfoLayout;

	private UUIItem? FatherIcon;

	private GeographPhotoItem? TargetPhotoItem;

	private bool IsCreatingTargetPhoto;

	private bool IsTargetPhotoDisposed;

	private string? TargetPhotoPath;

	private readonly Dictionary<string, int> MissionsInfoMap = new Dictionary<string, int>();

	private readonly Dictionary<EntityPhotoBehaviorNode, List<EntityIconItem>> NodeIconMap = new Dictionary<EntityPhotoBehaviorNode, List<EntityIconItem>>();

	private readonly Dictionary<string, EntityIconItem> InfoIconMap = new Dictionary<string, EntityIconItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		InfoLayout = new GenericLayoutNew<EntityInfoItem>((UUILayoutBase)(object)GetVerticalLayout(1), CreateInfoItem);
		FatherIcon = GetItem(5);
		UniTaskExtensions.Forget(PhotographController.Instance.CloseBlackScreen());
		PhotographController.Instance.TargetPreviewChanged += RefreshTargetPhoto;
		RefreshTargetPhoto();
	}

	private void RefreshTargetPhoto()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (IsTargetPhotoDisposed || IsDestroyOrDestroying)
		{
			return;
		}
		TargetPhotoPath = PhotographController.Instance.GetTargetPreviewImagePath();
		UUIItem item = GetItem(6);
		if (item == null || !((UnrealObject)item).IsValid())
		{
			return;
		}
		item.SetUIActive(!string.IsNullOrEmpty(TargetPhotoPath));
		if (!string.IsNullOrEmpty(TargetPhotoPath))
		{
			if (TargetPhotoItem != null)
			{
				TargetPhotoItem.SetPhotoPath(TargetPhotoPath);
			}
			else if (!IsCreatingTargetPhoto)
			{
				UniTaskExtensions.Forget(CreateTargetPhotoAsync(item));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateTargetPhotoAsync_003Ed__13))]
	private UniTask CreateTargetPhotoAsync(UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTargetPhotoAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTargetPhotoAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IsTargetPhotoDisposed = true;
		PhotographController.Instance.TargetPreviewChanged -= RefreshTargetPhoto;
		GeographPhotoItem? targetPhotoItem = TargetPhotoItem;
		if (targetPhotoItem != null)
		{
			UniTaskExtensions.Forget<bool>(targetPhotoItem.DestroyAsync());
		}
		TargetPhotoItem = null;
		if (InfoLayout != null)
		{
			InfoLayout.ClearChildren();
			InfoLayout = null;
		}
		NodeIconMap.Clear();
		MissionsInfoMap.Clear();
		InfoIconMap.Clear();
		FatherIcon = null;
	}

	public void Refresh(List<IInfoData> infoList)
	{
		MissionsInfoMap.Clear();
		int count = infoList.Count;
		for (int i = 0; i < count; i++)
		{
			MissionsInfoMap.Add(infoList[i].Text, i);
		}
		InfoLayout.RebuildLayoutByDataNew(infoList);
	}

	public void SetInfoPanelVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(bVisible);
	}

	public void UpdateIcons(List<IPositionData> positionList, EntityPhotoBehaviorNode? node)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> hashSet = new HashSet<string>();
		foreach (IPositionData position in positionList)
		{
			hashSet.Add(position.Id);
		}
		foreach (IPositionData position2 in positionList)
		{
			if (!InfoIconMap.ContainsKey(position2.Id))
			{
				EntityIconItem entityIconItem = new EntityIconItem(LguiUtil.Instance.CopyItem(FatherIcon, (USceneComponent?)(object)GetItem(0)));
				UniTaskExtensions.Forget(entityIconItem.CreateByActorAsync(((UActorComponent)entityIconItem.GetItsItem()).GetOwner()));
				if (entityIconItem == null)
				{
					Log.Instance.Info((ELogModule)230, (ELogAuthor)46, "tempUiItem为空", new ReadOnlySpan<(string, object)>(("名称：", (object)position2.Id)));
					continue;
				}
				entityIconItem.SetUiActive(visibility: true);
				entityIconItem.InitSpr();
				InfoIconMap.Add(position2.Id, entityIconItem);
				if (NodeIconMap.ContainsKey(node))
				{
					List<EntityIconItem> list = NodeIconMap[node];
					if (list != null && !list.Contains(entityIconItem))
					{
						list.Add(entityIconItem);
						NodeIconMap[node] = list;
					}
				}
				else
				{
					List<EntityIconItem> list2 = new List<EntityIconItem>();
					list2.Add(entityIconItem);
					NodeIconMap.Add(node, list2);
				}
				Move(entityIconItem, position2.Vector, bNotShow: true, position2.IsOptional, position2.IsOptionalFinished, node);
			}
			else
			{
				EntityIconItem entityIcon = InfoIconMap[position2.Id];
				Move(entityIcon, position2.Vector, position2.NotShow, position2.IsOptional, position2.IsOptionalFinished, node);
			}
		}
		if (node == null || !NodeIconMap.TryGetValue(node, out List<EntityIconItem> value))
		{
			return;
		}
		foreach (KeyValuePair<string, EntityIconItem> item in InfoIconMap)
		{
			if (value.Contains(item.Value) && !hashSet.Contains(item.Key))
			{
				Move(item.Value, null, bNotShow: true, bIsOptional: false, bIsOptionalFinished: false, node);
			}
		}
	}

	public void Move(EntityIconItem entityIcon, Nullable vector2D, bool bNotShow, bool bIsOptional, bool bIsOptionalFinished, EntityPhotoBehaviorNode node)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem itsItem = entityIcon.GetItsItem();
		itsItem.SetUIActive(true);
		if (vector2D.HasValue)
		{
			itsItem.SetAnchorOffset(vector2D.Value);
		}
		if (bIsOptionalFinished | bNotShow)
		{
			entityIcon.UpdateNowIcon(ESprColor.None);
			return;
		}
		if (bIsOptional)
		{
			entityIcon.UpdateNowIcon(ESprColor.Green);
			return;
		}
		bool value = false;
		if (node.RangeEntity != 0 && PhotographController.Instance.PhotoMissionFinishMap.TryGetValue(node.RangeEntity, out value))
		{
			entityIcon.UpdateNowIcon((!value) ? ESprColor.Yellow : ESprColor.Green);
		}
		else
		{
			entityIcon.UpdateNowIcon(ESprColor.Yellow);
		}
	}

	public EntityInfoItem? GetInfoItemByDesc(string id)
	{
		if (MissionsInfoMap.TryGetValue(id, out var value))
		{
			return InfoLayout.GetLayoutItemByIndex(value);
		}
		return null;
	}

	private ILayoutItem<EntityInfoItem> CreateInfoItem(object data, UUIItem uiItem, int index)
	{
		EntityInfoItem entityInfoItem = new EntityInfoItem();
		entityInfoItem.SetRootActor(((UActorComponent)uiItem).GetOwner());
		entityInfoItem.InitSpr();
		entityInfoItem.Refresh((IInfoData)data);
		return new LayoutItem<EntityInfoItem>
		{
			Key = index,
			Value = entityInfoItem
		};
	}
}
