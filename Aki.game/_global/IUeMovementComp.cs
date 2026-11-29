public interface IUeMovementComp
{
	UeSkeletalTickManageComponent? SkelTickMgr { get; set; }

	bool CanTickDefault();

	bool CanTickWithDistance();

	void PreProxyTick(float delta);

	void ProxyTick();
}
