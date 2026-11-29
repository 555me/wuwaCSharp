using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class AnimalBornMontageInfo
{
	public UAnimMontage? Start;

	public UAnimMontage? Loop;

	public UAnimMontage? Branch;

	public UAnimMontage? End;

	public List<UAnimMontage> BranchList = new List<UAnimMontage>();

	public string StartPath = "";

	public string LoopPath = "";

	public string EndPath = "";

	public string BranchPath = "";

	public int BranchLoadedCount;

	public List<string> BranchPathList = new List<string>();

	public bool StartReady;

	public bool LoopReady;

	public bool BranchReady;

	public bool EndReady;

	public void Init(AnimalStandbyMontage config)
	{
		StartPath = (IsPathValid(config.MontageStart) ? config.MontageStart : "");
		LoopPath = (IsPathValid(config.MontageLoop) ? config.MontageLoop : "");
		EndPath = (IsPathValid(config.MontageEnd) ? config.MontageEnd : "");
		if (IsPathValid(config.MontageBranch1))
		{
			BranchPathList.Add(config.MontageBranch1);
		}
		if (IsPathValid(config.MontageBranch2))
		{
			BranchPathList.Add(config.MontageBranch2);
		}
		if (IsPathValid(config.MontageBranch3))
		{
			BranchPathList.Add(config.MontageBranch3);
		}
		if (IsPathValid(config.MontageBranch4))
		{
			BranchPathList.Add(config.MontageBranch4);
		}
	}

	protected bool IsPathValid(string? path)
	{
		if (path != null && path != "")
		{
			return path != "None";
		}
		return false;
	}

	public bool IsAssetReady()
	{
		if (StartReady && LoopReady && BranchReady)
		{
			return EndReady;
		}
		return false;
	}

	public bool IsConfigValid()
	{
		bool num = StartPath != "" && StartPath != "None";
		bool flag = LoopPath != "" && LoopPath != "None";
		return num | flag;
	}

	public UAnimMontage? GetStartMontage()
	{
		UAnimMontage? start = Start;
		if (start == null || !((UnrealObject)start).IsValid())
		{
			return Loop;
		}
		return Start;
	}
}
