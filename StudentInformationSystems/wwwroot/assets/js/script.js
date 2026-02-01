window.onscroll = function() {scrollFunction()};

function scrollFunction() {
  if (document.body.scrollTop > 40 || document.documentElement.scrollTop > 40) {
    document.getElementById("Language-choose").style.display = "none";
    document.getElementById("Logout").style.display = "inline";
   document.getElementById("Languages").style.transition="1s";
   document.getElementById("Logo-img").style.transition="0.5s";
   document.getElementById("Logo-img").style.width = "40px";
   document.getElementById("Languages").classList.remove("pt-3");
  } else {
    document.getElementById("Language-choose").style.display = "block";
   document.getElementById("Logo-img").style.transition="0.5s";
    document.getElementById("Logo-img").style.width = "60px";

   
}}

document.getElementById('e').value = new Date().toISOString().substring(0, 10);

$('#aze,#rus').on('click', function(){
 
  swal("Opss!", "This function does not work temporarily");
})