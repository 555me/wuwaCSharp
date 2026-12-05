using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class RefResourceQuestListTable : TableReader<RefResourceQuestListRow>
{
	protected override string GetTableName()
	{
		return "RefResourceQuestList";
	}

	protected override string GetDbFile()
	{
		return "db_refresourcequestlist.db";
	}

	protected override string GetIdString()
	{
		return "BitId";
	}

	public override RefResourceQuestListRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		RefResourceQuestListRow refResourceQuestListRow = new RefResourceQuestListRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		Table val = new Table(num, byteBuffer);
		int num2 = 0;
		num2 = val.__offset(4);
		refResourceQuestListRow.BitId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(6);
		refResourceQuestListRow.QuestId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(8);
		refResourceQuestListRow.HasRefResource = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		return refResourceQuestListRow;
	}
}
