using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelFlow.Node;

namespace CSharpScript.Game.LevelFlow.Section;

public class LevelFlowSection : IStaticVariableResetter
{
	public readonly int SectionId;

	private static int SelfIncrementId;

	private readonly List<LevelFlowNode> NodeList = new List<LevelFlowNode>();

	private readonly List<LevelFlowNode> ResetNodeList = new List<LevelFlowNode>();

	private readonly HashSet<LevelFlowNode> NodeSet = new HashSet<LevelFlowNode>();

	private Action<LevelFlowSection, bool>? CompleteCallBack;

	private Action<LevelFlowSection, bool>? ResetCompleteCallBack;

	static LevelFlowSection()
	{
		StaticVariableRegister.RegisterAndExecute((System.Action)CreateStaticDefaultValue, (System.Action)ResetStaticDefaultValue);
	}

	public LevelFlowSection(List<LevelFlowNode> nodeList, List<LevelFlowNode> resetNodeList)
	{
		ResetNodeList = resetNodeList;
		SectionId = SelfIncrementId++;
		NodeList = nodeList;
	}

	public void BindCompleteCallBack(Action<LevelFlowSection, bool> completeCallBack)
	{
		CompleteCallBack = completeCallBack;
	}

	public void BindResetCompleteCallBack(Action<LevelFlowSection, bool> completeCallBack)
	{
		ResetCompleteCallBack = completeCallBack;
	}

	public void Enter()
	{
		NodeSet.Clear();
		foreach (LevelFlowNode node in NodeList)
		{
			NodeSet.Add(node);
			node.BindCompleteCallBack(OnNodeComplete);
		}
		foreach (LevelFlowNode item in NodeSet)
		{
			item.Enter();
		}
	}

	public void Tick(float deltaTime)
	{
		foreach (LevelFlowNode item in NodeSet)
		{
			item.Tick(deltaTime);
		}
	}

	public void Exit()
	{
		foreach (LevelFlowNode node in NodeList)
		{
			node.Exit();
		}
		NodeSet.Clear();
		NodeList.Clear();
		CompleteCallBack = null;
	}

	public void Reset()
	{
		foreach (LevelFlowNode node in NodeList)
		{
			node.Reset();
		}
		NodeSet.Clear();
		foreach (LevelFlowNode resetNode in ResetNodeList)
		{
			NodeSet.Add(resetNode);
		}
		foreach (LevelFlowNode resetNode2 in ResetNodeList)
		{
			resetNode2.BindCompleteCallBack(OnResetNodeComplete);
			resetNode2.Enter();
		}
	}

	private void OnNodeComplete(LevelFlowNode node, bool isSuccess)
	{
		if (!isSuccess)
		{
			CompleteCallBack?.Invoke(this, arg2: false);
			return;
		}
		node.Exit();
		NodeSet.Remove(node);
		if (NodeSet.Count == 0)
		{
			CompleteCallBack?.Invoke(this, arg2: true);
		}
	}

	private void OnResetNodeComplete(LevelFlowNode node, bool isSuccess)
	{
		if (!isSuccess)
		{
			ResetCompleteCallBack?.Invoke(this, arg2: false);
			return;
		}
		node.Exit();
		NodeSet.Remove(node);
		if (NodeSet.Count != 0)
		{
			return;
		}
		foreach (LevelFlowNode resetNode in ResetNodeList)
		{
			resetNode.Reset();
		}
		ResetCompleteCallBack?.Invoke(this, arg2: true);
	}

	public static void CreateStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}
}
