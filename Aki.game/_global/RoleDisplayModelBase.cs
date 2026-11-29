public abstract class RoleDisplayModelBase
{
	private int IdInternal;

	private string NameInternal;

	private int SkinIdInternal;

	private int ElementIdInternal;

	private int LevelInternal;

	private bool IsInTeamInternal;

	private bool IsTrialInternal;

	private bool IsNewInternal;

	private ERoleTypeTag TypeTagInternal;

	public int Id => IdInternal;

	public string Name => NameInternal;

	public int SkinId => SkinIdInternal;

	public int ElementId => ElementIdInternal;

	public int Level => LevelInternal;

	public bool IsInTeam => IsInTeamInternal;

	public bool IsTrial => IsTrialInternal;

	public bool IsNew => IsNewInternal;

	public ERoleTypeTag TypeTag => TypeTagInternal;

	public abstract ERoleDisplaySourceType SourceType { get; }

	public abstract RoleDataBase? OriginRoleData { get; }

	protected void InitBase(RoleDisplayModelBaseInitParams param)
	{
		IdInternal = param.Id;
		NameInternal = param.Name;
		SkinIdInternal = param.SkinId;
		ElementIdInternal = param.ElementId;
		LevelInternal = param.Level;
		IsInTeamInternal = param.IsInTeam;
		IsTrialInternal = param.IsTrial;
		IsNewInternal = param.IsNew;
		TypeTagInternal = param.TypeTag;
	}
}
