using System;
using Cysharp.Threading.Tasks;
using UnrealEngine;

[UnitTest]
public class LoadResourceTest : UnitTestBase
{
	public override string Name => "LoadResourceTest";

	public override UniTask<bool> Run(params object[] args)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		string text = "/Game/Aki/Map/Level/Other/IOS_TEST/InstanceTree_ios_test";
		UWorld item = ResourceSystem.Instance.Load<UWorld>(text, "js_undefined");
		Info("同步加载Level", ("Name", (object)item));
		string text2 = "/Game/Aki/Data/Entity/CDT_ModelConfig.CDT_ModelConfig";
		Info("异步加载DataTable(开始)", ("Path", (object)text2));
		UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
		ResourceSystem.Instance.LoadAsync<UDataTable>(text2, (Action<UDataTable, string>)((UDataTable? asset, string path) =>
		{
			Info("异步加载DataTable(结束)", ("DataTableName", (object)asset));
			tcs.TrySetResult(asset != null);
		}), 100, "js_undefined");
		return tcs.Task;
	}
}
