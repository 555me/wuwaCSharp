using System.Collections.Generic;

public delegate int TPhantomSortFunction(PhantomBattleData a, PhantomBattleData b, int roleId, int fetterGroupId, IReadOnlyList<int> equipIdNow, int? subGroupId);
