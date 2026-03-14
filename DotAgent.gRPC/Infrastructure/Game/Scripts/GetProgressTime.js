() => {
  const parseTime = (timeStr) => {
    const rawParts = String(timeStr ?? "").match(/\d+/g) || [];
    if (rawParts.length === 0) return 0;

    const parts = rawParts.map((part) => parseInt(part, 10));

    if (parts.length === 1) {
      return parts[0];
    }

    if (parts.length === 2) {
      const [minutes, seconds] = parts;

      return minutes * 60 + seconds;
    }

    const [hours, minutes, seconds] = parts.slice(-3);

    return hours * 3600 + minutes * 60 + seconds;
  };

  const rawBuildingTime =
    document.getElementById("buildingConstructionTime")?.innerHTML ?? "00:00";
  const rawResearchTime =
    document.getElementById("ongoingResearchTime")?.innerHTML ?? "00:00";

  const buildingTime = parseTime(rawBuildingTime);
  const researchTime = parseTime(rawResearchTime);

  if (buildingTime > researchTime) {
    return buildingTime;
  }

  return researchTime;
};
