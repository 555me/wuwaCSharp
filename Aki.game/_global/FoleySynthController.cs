using System.Collections.Generic;

public class FoleySynthController
{
	private readonly List<FoleySynthHandlerBase> Handlers = new List<FoleySynthHandlerBase>();

	private FoleySynthAllConfig? Config;

	public CharacterActorComponent ActorComp { get; private set; }

	public CharacterAkComponent AkComp { get; private set; }

	public BaseTagComponent TagComp { get; private set; }

	public FoleySynthController(CharacterActorComponent actorComp, CharacterAkComponent akComp, BaseTagComponent tagComp)
	{
		ActorComp = actorComp;
		AkComp = akComp;
		TagComp = tagComp;
	}

	public void Init(FoleySynthAllConfig? allConfig)
	{
		if (allConfig != null)
		{
			Config = allConfig;
			InitConfig(allConfig);
		}
	}

	public void Tick(float deltaTime)
	{
		FoleySynthAllConfig? config = Config;
		if (config == null || !config.IsLoadSuccess() || (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.冲刺"])))
		{
			return;
		}
		foreach (FoleySynthHandlerBase handler in Handlers)
		{
			handler.Tick(deltaTime);
		}
	}

	public void Clear()
	{
		foreach (FoleySynthHandlerBase handler in Handlers)
		{
			handler.Clear();
		}
		Handlers.Clear();
		Config = null;
	}

	public void SetDebug(bool debug, int[] models)
	{
		foreach (int num in models)
		{
			if (num < Handlers.Count)
			{
				Handlers[num].SetDebug(debug);
			}
		}
	}

	private void InitConfig(FoleySynthAllConfig allConfig)
	{
		if (allConfig.FoleySynthModel1Configs.Count > 0)
		{
			FoleySynthModel1Handler foleySynthModel1Handler = new FoleySynthModel1Handler(ActorComp, AkComp, 2);
			foleySynthModel1Handler.Init(allConfig.FoleySynthModel1Configs);
			Handlers.Add(foleySynthModel1Handler);
		}
		if (allConfig.FoleySynthModel2Configs.Count > 0)
		{
			FoleySynthModel2Handler foleySynthModel2Handler = new FoleySynthModel2Handler(ActorComp, AkComp, allConfig.Model2AccelerationMaxCount);
			foleySynthModel2Handler.Init(allConfig.FoleySynthModel2Configs);
			foleySynthModel2Handler.VelocityMaxCount = allConfig.Model2VelocityMaxCount;
			Handlers.Add(foleySynthModel2Handler);
		}
	}
}
