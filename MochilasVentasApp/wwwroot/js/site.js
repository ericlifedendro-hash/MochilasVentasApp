const menu=document.getElementById('menu-toggle');
menu?.addEventListener('click',()=>{const open=document.getElementById('sidebar').classList.toggle('open');menu.setAttribute('aria-expanded',String(open));});
document.querySelectorAll('form[data-confirm]').forEach(form=>form.addEventListener('submit',e=>{if(!confirm(form.dataset.confirm))e.preventDefault();}));
