using Aki.Protocol;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public delegate void MessageRegisterCallback(AccessRangeType accessRangeType, AccessRangeResultType accessRangeResultType, Entity otherEntity, ErrorCode errorCode);
