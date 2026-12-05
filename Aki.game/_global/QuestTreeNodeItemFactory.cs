using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeNodeItemFactory : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAndLoadNode_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQuestTreeNodeItem> _003C_003Et__builder;

		public QuestTreeNodeItemFactory _003C_003E4__this;

		public QuestTreeNodeData nodeData;

		public UUIItem parent;

		private Awaiter<IQuestTreeNodeItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeItemFactory questTreeNodeItemFactory = _003C_003E4__this;
			IQuestTreeNodeItem result;
			try
			{
				Awaiter<IQuestTreeNodeItem> val;
				if (num != 0)
				{
					val = questTreeNodeItemFactory.Loader.LoadNodeItem(nodeData, parent).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CCreateAndLoadNode_003Ed__3>(ref val, ref this);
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

	private QuestTreeNodeItemLoader Loader;

	private static QuestTreeNodeItemFactory? _instance;

	public static QuestTreeNodeItemFactory Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new QuestTreeNodeItemFactory();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		InitializeLoader();
		return true;
	}

	public void InitializeLoader()
	{
		Loader = new QuestTreeNodeItemLoader();
		Loader.RegisterNodeType(EQuestTreeNodeType.Picture, typeof(QuestTreePictureNodeItem));
		Loader.RegisterNodeType(EQuestTreeNodeType.Text, typeof(QuestTreeTextNodeItem));
		Loader.RegisterNodeType(EQuestTreeNodeType.Series, typeof(QuestTreeSeriesNodeItem));
		Loader.RegisterNodeType(EQuestTreeNodeType.Container, typeof(QuestTreeNodeContainer));
	}

	[AsyncStateMachine(typeof(_003CCreateAndLoadNode_003Ed__3))]
	public UniTask<IQuestTreeNodeItem?> CreateAndLoadNode(QuestTreeNodeData nodeData, UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAndLoadNode_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQuestTreeNodeItem>.Create();
		obj._003C_003E4__this = this;
		obj.nodeData = nodeData;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAndLoadNode_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public QuestTreeNodeItemBase<TData>? CreateLogicalNodeItem<TData>(EQuestTreeNodeType type)
	{
		return Loader.CreateLogicalNodeItem<TData>(type);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		QuestTreeNodeItemFactory? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static QuestTreeNodeItemFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
