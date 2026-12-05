using System.Collections.Generic;

namespace CSharpScript.Game.Module.VehicleStream.StateMachineContainer;

public class VehicleTeam(int teamId) : StateMachineContainer
{
	private readonly Dictionary<long, VehicleTeamMember> MemberList = new Dictionary<long, VehicleTeamMember>();

	public override EStateContainerType Type => EStateContainerType.VehicleTeam;

	public override int Id => TeamId;

	public int TeamId { get; } = teamId;

	public VehicleTeamMember? GetVehicleMember(long creatureDataId)
	{
		MemberList.TryGetValue(creatureDataId, out VehicleTeamMember value);
		return value;
	}

	public void AddVehicleMember(long creatureDataId, VehicleTeamMember member)
	{
		MemberList[creatureDataId] = member;
		VehicleStreamModel.Instance.OnAddVehicleTeamMember(creatureDataId, member);
	}

	public void RemoveVehicleMember(long creatureDataId)
	{
		MemberList.Remove(creatureDataId);
		VehicleStreamModel.Instance.OnRemoveVehicleTeamMember(creatureDataId);
	}
}
