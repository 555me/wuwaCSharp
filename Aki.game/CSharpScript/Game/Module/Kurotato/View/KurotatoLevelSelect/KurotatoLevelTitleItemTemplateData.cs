namespace CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;

public class KurotatoLevelTitleItemTemplateData : MultiTemplateGridDataBase<KurotatoLevelTitleItemData, KurotatoLevelTitleItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override KurotatoLevelTitleItem CreateProxy()
	{
		return new KurotatoLevelTitleItem();
	}
}
