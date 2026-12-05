using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RoleVoiceLanguageTable : TableReader<RoleVoiceLanguageTableRow>
{
	protected override string GetTableName()
	{
		return "RoleVoiceLanguage";
	}

	protected override string GetDbFile()
	{
		return "db_menu.db";
	}

	protected override string GetIdString()
	{
		return "LanguageId";
	}

	public override RoleVoiceLanguageTableRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RoleVoiceLanguageTableRow roleVoiceLanguageTableRow = new RoleVoiceLanguageTableRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		Table val = new Table(num, byteBuffer);
		int num2 = 0;
		num2 = val.__offset(4);
		roleVoiceLanguageTableRow.LanguageId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(6);
		roleVoiceLanguageTableRow.Text = ((num2 != 0) ? (val.__string(num + num2) ?? "") : "");
		return roleVoiceLanguageTableRow;
	}
}
