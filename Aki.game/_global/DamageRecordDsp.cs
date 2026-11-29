public class DamageRecordDsp
{
	public float TimeStamp;

	public float DamageValue;

	public bool QteBegin;

	public bool InGame;

	public bool OutGame;

	public bool OutGameSkill;

	public DamageRecordDsp(float TimeStamp, float DamageValue, bool QteBegin, bool InGame, bool OutGame, bool OutGameSkill)
	{
		this.TimeStamp = TimeStamp;
		this.DamageValue = DamageValue;
		this.QteBegin = QteBegin;
		this.InGame = InGame;
		this.OutGame = OutGame;
		this.OutGameSkill = OutGameSkill;
	}
}
