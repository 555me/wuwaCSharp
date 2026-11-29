public interface IRoleDevRootTabData
{
	ERoleDevTabType TabIndex { get; set; }

	string TabName { get; set; }

	bool TabIsUpgrade { get; set; }

	bool TabIsFinish { get; set; }
}
