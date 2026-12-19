const revenue = document.querySelector("#daily-revenue");
if (revenue && window.Chart) {
  const values = JSON.parse(revenue.dataset.series);
  new Chart(revenue, {type:"bar",data:{labels:values.map(x=>x.day),datasets:[{label:"Revenue (PHP)",data:values.map(x=>x.amount),backgroundColor:"#527a77",borderRadius:4}]},options:{responsive:true,maintainAspectRatio:false,plugins:{legend:{display:false}},scales:{y:{beginAtZero:true}}}});
}
document.querySelectorAll("form[data-confirm]").forEach(form => {
  form.addEventListener("submit", async event => {
    if (!window.Swal || form.dataset.accepted) return;
    event.preventDefault();
    const result = await Swal.fire({title:form.dataset.confirm,showCancelButton:true,confirmButtonText:"Confirm"});
    if(result.isConfirmed){ form.dataset.accepted="yes"; form.requestSubmit(event.submitter); }
  });
});
