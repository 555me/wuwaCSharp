public class CommunicateViewOpenParam
{
	public int CommunicateId;

	public bool IsAutoAnswer;

	public CommunicateViewOpenParam(int communicateId, bool isAutoAnswer)
	{
		CommunicateId = communicateId;
		IsAutoAnswer = isAutoAnswer;
	}
}
