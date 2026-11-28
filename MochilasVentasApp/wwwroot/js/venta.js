const lines=document.querySelector('#lines'),tpl=document.querySelector('#line-template'),form=document.querySelector('#sale-form'),discount=document.querySelector('#Input_Descuento');
const mx=new Intl.NumberFormat('es-MX',{style:'currency',currency:'MXN'});
function update(){let subtotal=0,used=new Set(),warning='';[...lines.children].forEach((row,i)=>{const p=row.querySelector('.product'),q=row.querySelector('.quantity'),o=p.selectedOptions[0];p.name=`Input.Lineas[${i}].ProductoId`;p.id=`producto_${i}`;q.name=`Input.Lineas[${i}].Cantidad`;q.id=`cantidad_${i}`;row.querySelector('label').htmlFor=p.id;row.querySelector('.qty label').htmlFor=q.id;let qty=Number(q.value)||0,price=Number(o?.dataset.price)||0,amount=Math.round(price*100)*qty;subtotal+=amount;row.querySelector('.line-total').textContent=mx.format(amount/100);if(p.value){if(used.has(p.value))warning='No repitas productos; aumenta su cantidad.';used.add(p.value);if(qty>Number(o.dataset.stock))warning='Hay productos con existencias insuficientes.';}});let d=Math.min(100,Math.max(0,Number(discount.value)||0));let total=Math.round(subtotal*(1-d/100));document.querySelector('#subtotal').textContent=mx.format(subtotal/100);document.querySelector('#discount-amount').textContent=mx.format((subtotal-total)/100);document.querySelector('#total').textContent=mx.format(total/100);document.querySelector('#sale-warning').textContent=warning;return !warning;}
document.querySelector('#add-line').addEventListener('click',()=>{if(lines.children.length<100){lines.append(tpl.content.cloneNode(true));update();}});lines.addEventListener('click',e=>{if(e.target.closest('.remove-line')&&lines.children.length>1){e.target.closest('.sale-line').remove();update();}});form.addEventListener('input',update);form.addEventListener('change',update);form.addEventListener('submit',e=>{if(!update())e.preventDefault();});update();


// Búsqueda y alta rápida de clientes sin enviar ni reiniciar la venta.
(() => {
    const container = document.querySelector('#client-registration');
    const search = document.querySelector('#client-search');
    const select = document.querySelector('#Input_ClienteId');
    const add = document.querySelector('#add-client');
    const status = document.querySelector('#client-status');
    const hint = document.querySelector('#client-hint');
    if (!container || !search || !select || !add || !status || !hint) return;
    const saveButton = form.querySelector('button[type="submit"]');
    const customers = Array.from(select.options).filter(o => o.value).map(o => ({id:o.value, nombre:o.textContent.trim()}));
    const normalize = value => value.trim().toLocaleLowerCase('es-MX');
    let busy = false;
    function message(text, error = false) {
        status.textContent = text;
        status.className = error ? 'notice error' : 'notice';
        status.hidden = !text;
    }
    function render(selected = select.value) {
        const term = normalize(search.value);
        const matches = customers.filter(c => normalize(c.nombre).includes(term));
        select.replaceChildren(new Option('Selecciona un cliente', ''));
        matches.forEach(c => select.add(new Option(c.nombre, c.id)));
        select.value = matches.some(c => c.id === selected) ? selected : '';
        const exact = matches.filter(c => normalize(c.nombre) === term);
        if (term && exact.length === 1) select.value = exact[0].id;
        add.disabled = busy || !term || exact.length > 0;
        hint.textContent = !term ? 'Busca un cliente o escribe su nombre completo para registrarlo.' :
            exact.length ? 'Ya existe un cliente con ese nombre. Selecciona el registro correcto.' :
            matches.length ? 'Hay coincidencias. Selecciona una o agrega el nombre escrito como nuevo cliente.' :
            'No hay coincidencias. Pulsa Agregar cliente para registrar el nombre.';
    }
    search.addEventListener('input', () => { message(''); render(''); });
    search.addEventListener('keydown', e => { if (e.key === 'Enter') e.preventDefault(); });
    select.addEventListener('change', () => message(''));
    add.addEventListener('click', async () => {
        const nombre = search.value.trim();
        if (!nombre || busy) return;
        const token = form.querySelector('input[name="__RequestVerificationToken"]');
        if (!token) { message('No se pudo validar el formulario. Recarga la página.', true); return; }
        busy = true; add.disabled = true; search.disabled = true; select.disabled = true;
        if (saveButton) saveButton.disabled = true;
        add.textContent = 'Guardando cliente…';
        message('');
        try {
            const data = new FormData();
            data.append('nombre', nombre);
            data.append('__RequestVerificationToken', token.value);
            const res = await fetch(container.dataset.url, { method:'POST', body:data, credentials:'same-origin' });
            const result = await res.json().catch(() => null);
            if (!res.ok || !result?.id) throw new Error(result?.mensaje || 'No se pudo registrar el cliente. Revisa la conexión e intenta nuevamente.');
            const id = String(result.id);
            if (!customers.some(c => c.id === id)) customers.push({id, nombre:result.nombre});
            customers.sort((a,b) => a.nombre.localeCompare(b.nombre,'es-MX'));
            search.value = '';
            render(id);
            message(result.existente ? 'Cliente existente seleccionado.' : 'Cliente registrado y seleccionado correctamente.');
        } catch (err) { message(err.message || 'No se pudo registrar el cliente.', true); }
        finally {
            busy = false; search.disabled = false; select.disabled = false;
            if (saveButton) saveButton.disabled = false;
            add.textContent = '+ Agregar cliente'; render();
        }
    });
    form.addEventListener('submit', e => { if (busy) e.preventDefault(); });
    render();
})();
