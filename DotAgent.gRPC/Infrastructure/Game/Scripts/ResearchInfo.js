() => {
  const ENERGY_PRODUCERS = ["Solar Power Plant", "Fusion Reactor"];

  const parseNum = (s) => {
    const m = String(s ?? "").match(/-?\d+/);
    return m ? parseInt(m[0], 10) : 0;
  };

  const parseTime = (timeStr) => {
    const rawParts = String(timeStr ?? "").match(/\d+/g) || [];
    if (rawParts.length === 0) return 0;

    const parts = rawParts.map((part) => parseInt(part, 10));

    if (parts.length === 1) {
      // ss
      return parts[0];
    }

    if (parts.length === 2) {
      // mm:ss
      const [minutes, seconds] = parts;
      return minutes * 60 + seconds;
    }

    const [hours, minutes, seconds] = parts.slice(-3);
    return hours * 3600 + minutes * 60 + seconds;
  };

  function parseTechnology(el) {
    const name = el.id;

    const levelText = el.querySelector(".building-level")?.textContent || "";
    const level = parseNum(levelText);

    const energyItem = [...el.querySelectorAll(".info-item")].find((x) =>
      x.textContent.toLowerCase().includes("energy"),
    );

    const energyText = energyItem?.querySelector("span")?.textContent || "0";
    const energy = parseNum(energyText);

    const timeItem = [...el.querySelectorAll(".info-item")].find((x) =>
      x.textContent.toLowerCase().includes("duration"),
    );

    const timeText = timeItem?.querySelector("span")?.textContent || "0";
    const time = parseTime(timeText);

    // availability
    const upgradeBtn = el.querySelector(".upgrade-btn");
    const available = !upgradeBtn?.classList.contains("disabled");

    // costs
    const costs = [...el.querySelectorAll(".required-resource-item")].map(
      (item) => {
        const style =
          item.querySelector(".resource-icon")?.getAttribute("style") || "";
        const match = style.match(/resource\/(.*?)\.png/);
        const resource = match ? match[1] : null;

        const amountText =
          item.querySelector(".resource-amount")?.textContent || "0";
        const amount = parseNum(amountText);

        return { resource, amount };
      },
    );

    // required technologies (nullable)
    const techItems = el.querySelectorAll(".required-technology-item");

    let requiredTechnologies = [];

    if (techItems.length > 0) {
      requiredTechnologies = [...techItems].map((item) => {
        const style = item.getAttribute("style") || "";

        // extract tech/building name from image path
        const match = style.match(/\/(building|research)\/(.*?)\.gif/);
        let name = match ? match[2].toLowerCase() : null;
        if (name) name = name.replace(/_/g, " ");

        const infoText =
          item.querySelector(".required-technology-info")?.textContent || "0/0";
        const [current, required] = infoText.split("/").map(parseNum);

        return {
          name,
          current,
          required,
        };
      });
    }

    return {
      name,
      level,
      energy: ENERGY_PRODUCERS.includes(name) ? energy : 0 - energy,
      available,
      costs,
      requiredTechnologies,
      time,
    };
  }

  return JSON.stringify(
    Array.from(document.querySelectorAll(".research-detail")).map(
      (technology) => parseTechnology(technology),
    ),
  );
};
