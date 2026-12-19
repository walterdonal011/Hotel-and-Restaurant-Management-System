for (const table of document.querySelectorAll("table")) {
  const rows = [...table.rows].slice(1);
  if (rows.length <= 12 || !table.rows[0]?.querySelector("th") || table.querySelector(".booked")) continue;
  const heading = table.closest("section")?.querySelector("h2")?.textContent || "records";
  const controls = document.createElement("div");
  controls.className = "table-tools";
  const search = document.createElement("input");
  search.type = "search";
  search.placeholder = "Search " + heading.toLowerCase();
  search.setAttribute("aria-label",search.placeholder);
  const status = document.createElement("span");
  status.setAttribute("aria-live","polite");
  const previous = document.createElement("button");
  const next = document.createElement("button");
  previous.type=next.type="button";previous.textContent="Previous";next.textContent="Next";
  controls.append(search,previous,next,status);table.before(controls);
  let page=0, column=-1, ascending=true;
  const collator = new Intl.Collator(undefined,{numeric:true,sensitivity:"base"});
  function update() {
    const query=search.value.trim().toLowerCase();
    const matches=rows.filter(row=>row.textContent.toLowerCase().includes(query));
    if (column>=0) matches.sort((a,b)=>collator.compare(a.cells[column]?.textContent||"",b.cells[column]?.textContent||"")*(ascending?1:-1));
    const pages=Math.max(1,Math.ceil(matches.length/12));
    page=Math.max(0,Math.min(page,pages-1));
    rows.forEach(row=>row.hidden=true);
    matches.slice(page*12,page*12+12).forEach(row=>{row.hidden=false;row.parentElement.append(row);});
    status.textContent=matches.length ? "Page "+(page+1)+" of "+pages+" · "+matches.length+" records" : "No matches";
    previous.disabled=page===0;next.disabled=page+1>=pages;
  }
  search.addEventListener("input",()=>{page=0;update();});
  previous.onclick=()=>{page--;update();};next.onclick=()=>{page++;update();};
  [...table.rows[0].cells].forEach((th,i)=>{
    const button=document.createElement("button");button.type="button";button.className="sort";button.textContent=th.textContent;
    button.setAttribute("aria-label","Sort by "+th.textContent);
    button.onclick=()=>{ascending=column===i?!ascending:true;column=i;page=0;update();};
    th.replaceChildren(button);
  });
  update();
}
