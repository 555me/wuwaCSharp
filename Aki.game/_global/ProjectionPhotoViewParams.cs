using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

public class ProjectionPhotoViewParams : TPartialMultipleView
{
	public long EntityId;

	public int PbDataId;

	public IProjectionMachine Config;

	public Action<bool>? FinishCallback;
}
