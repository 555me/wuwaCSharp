using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;

public sealed class DangoBrawlOperationDispatcher
{
	private readonly Dictionary<EDangoBrawlOptionType, IInteractionOperation> Operations = new Dictionary<EDangoBrawlOptionType, IInteractionOperation>();

	public DangoBrawlOperationDispatcher()
	{
		Register(new RotateOperation());
		Register(new ReplaceOperation());
		Register(new SellOperation());
		Register(new RevertOperation());
	}

	private void Register(IInteractionOperation op)
	{
		Operations[op.Type] = op;
	}

	public IInteractionOperation? Get(EDangoBrawlOptionType type)
	{
		if (!Operations.TryGetValue(type, out IInteractionOperation value))
		{
			return null;
		}
		return value;
	}

	public bool CanExecute(EDangoBrawlOptionType type, int targetUid = -1)
	{
		return Get(type).CanExecute(new OperationContext(targetUid));
	}

	public UniTask<bool> Execute(EDangoBrawlOptionType type, int targetUid = -1)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return Get(type).Execute(new OperationContext(targetUid));
	}

	public void Start()
	{
		EventSystem.Instance.Add<int>(EEventName.OnDangoBrawlRotateRequest, OnRotateRequest);
	}

	public void Stop()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnDangoBrawlRotateRequest, OnRotateRequest);
	}

	private void OnRotateRequest(int uid)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(Execute(EDangoBrawlOptionType.Rotate, uid));
	}
}
